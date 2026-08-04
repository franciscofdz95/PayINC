/*
  * EventTracker.js
 * Portable UI event tracker. Captures page views, button clicks, and form submissions.
 * Posts batched events to a configurable endpoint. Vanilla ES5, no dependencies.
 *
 * Configured via window.EventTrackerConfig (set by the HttpModule before this script loads):
 *   enabled, endpoint, appName, flushIntervalMs, flushBatchSize, maxBatchSize, sampleRate
 * TES-141 Fady Massoud/Mike Hojati
 */
(function (w, d) {
    var STORAGE_KEY = '_et_queue';
    var DEFAULTS = {
        enabled: true,
        endpoint: '',
        appName: 'unknown',
        flushIntervalMs: 5000,
        flushBatchSize: 25,
        batchSize: 100,
        sampleRate: 1.0,
        captureSelectors: 'button, input[type=submit], input[type=button], a[role=button], [data-track]',
        debug: false
    };

    var cfg = (w.EventTrackerConfig || {});
    var C = {};
    for (var k1 in DEFAULTS) C[k1] = DEFAULTS[k1];
    for (var k2 in cfg) C[k2] = cfg[k2];

    if (!C.appName || C.appName === 'unknown') {
        try {
            var h = (location.hostname || '').toLowerCase();
            if (h.indexOf('pxp') >= 0) C.appName = 'PXP';
            else if (h.indexOf('insight') >= 0) C.appName = 'Insight';
            else if (h.indexOf('zeus') >= 0) C.appName = 'Zeus';
        } catch (e) { }
    }

    // transactionId and transactionType will be populated from backend response and stored on C.transactionId and C.transactionType for subsequent events.

    if (!C.enabled || !C.endpoint || w.EVENT_TRACKER_DISABLE === true || Math.random() > C.sampleRate) return;

    var serverDisabled = false;
    var flushTimer = null;
    var sessionId = (function () {
        try {
            var s = sessionStorage.getItem('_etSessionId');
            if (!s) { s = guid(); sessionStorage.setItem('_etSessionId', s); }
            return s;
        } catch (e) { return guid(); }
    })();
    var pageStart = Date.now();

    function guid() {
        return 'xxxxxxxx-xxxx-4xxx-yxxx-xxxxxxxxxxxx'.replace(/[xy]/g, function (c) {
            var r = Math.random() * 16 | 0;
            var v = c === 'x' ? r : (r & 0x3 | 0x8);
            return v.toString(16);
        });
    }

    function getQueue() {
        try { return JSON.parse(localStorage.getItem(STORAGE_KEY) || '[]'); }
        catch (e) { return []; }
    }

    function saveQueue(q) {
        try { localStorage.setItem(STORAGE_KEY, JSON.stringify(q)); }
        catch (e) { }
    }

    var MAX_RETRIES = 5;
    var MAX_QUEUE = 500;

    function enqueue(type, data) {
        if (serverDisabled) return;
        try {
            var q = getQueue();
            var transactionIdVal = C.transactionId ? C.transactionId : null;
            var transactionTypeVal = C.transactionType ? C.transactionType : null;
            var transTypeIdVal = C.transTypeId ? C.transTypeId : null;
            q.push({
                ts: Date.now(), type: type, sessionId: sessionId,
                transactionId: transactionIdVal,
                transactionType: transactionTypeVal,
                transTypeId: transTypeIdVal,
                page: location.pathname + location.search,
                title: d.title || '', data: data || {},
                _retry: 0
            });
            if (q.length > MAX_QUEUE) q.splice(0, q.length - MAX_QUEUE);
            saveQueue(q);
            if (q.length >= C.flushBatchSize) flush(false);
            else scheduleFlush();
        } catch (e) { }
    }

    function scheduleFlush() {
        if (flushTimer) return;
        flushTimer = setTimeout(function () {
            flushTimer = null;
            flush(false);
        }, C.flushIntervalMs);
    }

    function flush(useBeacon) {
        if (serverDisabled) return;
        try {
            var q = getQueue();
            if (!q.length) return;
            var batch = q.splice(0, C.batchSize);
            saveQueue(q);
            var body = JSON.stringify({ appName: C.appName, events: batch });

            if (useBeacon && navigator.sendBeacon) {
                navigator.sendBeacon(C.endpoint, new Blob([body], { type: 'application/json' }));
                return;
            }

            var xhr = new XMLHttpRequest();
            xhr.open('POST', C.endpoint, true);
            xhr.setRequestHeader('Content-Type', 'application/json');
            xhr.onreadystatechange = function () {
                if (xhr.readyState !== 4) return;
                try {
                    if (xhr.status === 200) {
                        var j = JSON.parse(xhr.responseText || '{}');
                        if (j && j.disabled) serverDisabled = true;
                    } else {
                        var survivors = [];
                        for (var i = 0; i < batch.length; i++) {
                            var ev = batch[i];
                            ev._retry = (ev._retry || 0) + 1;
                            if (ev._retry <= MAX_RETRIES) survivors.push(ev);
                        }
                        if (survivors.length) {
                            var cur = getQueue();
                            saveQueue(survivors.concat(cur));
                        }
                    }
                } catch (e) { }
            };
            xhr.send(body);
        } catch (e) { }
    }

    function describe(el) {
        if (!el) return {};
        try {
            var text = (el.textContent || el.value || '').replace(/\s+/g, ' ').trim();
            return {
                tag: el.tagName,
                id: el.id || '',
                name: el.name || '',
                cls: el.className || '',
                text: text.substring(0, 80),
                selector: cssPath(el)
            };
        } catch (e) { return { tag: el.tagName || '' }; }
    }

    function cssPath(el) {
        try {
            if (el.id) return '#' + el.id;
            var parts = [], cur = el, depth = 0;
            while (cur && cur.nodeType === 1 && depth < 5) {
                var part = cur.tagName.toLowerCase();
                if (cur.className) part += '.' + String(cur.className).trim().split(/\s+/).join('.');
                parts.unshift(part);
                cur = cur.parentElement;
                depth++;
            }
            return parts.join(' > ');
        } catch (e) { return ''; }
    }

    // Initial check on load: if there are leftover events, schedule a flush
    if (getQueue().length > 0) scheduleFlush();

    enqueue('pageview_start', { referrer: d.referrer });

    d.addEventListener('click', function (e) {
        try {
            var el = e.target && e.target.closest ? e.target.closest(C.captureSelectors) : null;
            if (el) enqueue('click', { element: describe(el) });
        } catch (err) { }
    }, true);

    d.addEventListener('submit', function (e) {
        try {
            var f = e.target;
            enqueue('submit', {
                form: { id: f.id || '', name: f.name || '', action: f.action || '' },
                fieldCount: f.elements ? f.elements.length : 0
            });
            flush(false);
        } catch (err) { }
    }, true);

    function drain() {
        try { enqueue('pageview_end', { dwellMs: Date.now() - pageStart }); } catch (e) { }
        try { flush(true); } catch (e) { }
    }

    d.addEventListener('visibilitychange', function () {
        try { if (d.visibilityState === 'hidden') flush(true); } catch (e) { }
    });
    w.addEventListener('beforeunload', drain);
    w.addEventListener('pagehide', drain);

    w.EventTracker = {
        track: function (type, data) { enqueue(type, data); },
        flush: function () { flush(false); },
        config: C
    };
})(window, document);
