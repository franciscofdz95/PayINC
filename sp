  
/******************************************************************************************  
-- Procedure:  dbo.sp_ReportChargebackDetails_Paging1  
-- Developer:  ?  
-- Description:  This procedure returns changeback details based on parameters  
-- Creation Date: 06/27/2012  
--  
-- Modification Log:  
-- Date   Developer   Comments  
-- ---------- ---------------- ----------------  
-- 07/27/2013 Sophaktra Tol  Added @CBCaseID, @CBCaseUID, @ChargebackUID, and @RetrievalUID parameters  
-- 08/22/2013 Sophaktra Tol  Added or ( r.SourceReportName = ''Merlin'' and isnull(r.RequestID,'''') <> '''' )) code  
-- 12/06/2013 Vishal Patel  Modified code to use Encrypted value for Card mask, instead of actual column (Card Mask column will be removed)  
-- 11/12/2014 Vishal Patel  Modified code to decrypt PaymentTokenID  
-- 12/02/2014 Vishal Patel  Removed reference to Encrypted Card Number  
-- 06/18/2015 eluxa    Added PrevMerchantID to result set  
-- 10/19/2016 Asheesh Barua  Making the changes to manage the wells to woodforest migration.  
-- 06/11/2020 Vishal Patel  Added ( ) for @CBSequenceNumber condition  
-- 08/24/2021 Amit Patne   Passed @ZID as it was not supplied in Search functionality  
-- 08/16/2022   Ariel M. Garcia  DM-2769.- We exclude Case Numbers belonging to RDR  
-- 04/12/2023   Saul Solis   DM-4518 - Change the exclusion of RDR using IsRDR column to improve performance  
-- 07/07/2023   Raul Vazquez  INC0209084 - fix IsRDR filters  
-- 08/23/2023 Raul Vazquez  DM-3332 - CB Case search by DateSearchBy  
--07/26/2023 Ani     DM-5868 - returning 'Recommended Respond By' (Report Date +10 days)  
--05/01/2026 Richard Martinez DM-7327 Adding vivibility for CardNumberFirst6 and CardNumberLast4  
******************************************************************************************/  
CREATE PROCEDURE [dbo].[sp_ReportChargebackDetails_Paging1]  
    @PageSize                INT = 10  
    ,@CurrentPage            INT = 1  
    ,@SortOrder              VARCHAR(50) = ''  
    ,@SortDirection          INT = 0  
    ,@FromDate               DATETIME = NULL  
    ,@ToDate                 DATETIME = NULL  
    ,@MID                    VARCHAR(25) = NULL  
    ,@CardTypeList           VARCHAR(100) = NULL  
    ,@DataSourceID           INT = NULL  
    ,@AuthSource             NVARCHAR(10) = NULL  
    ,@AuthCode               NCHAR(10) = NULL  
    ,@CardNoLastFour         CHAR(4) = NULL  
    ,@CBAmount               MONEY = NULL  
    ,@CBTransType            INT = NULL  
    ,@CBType                 INT = NULL  
    ,@CBCaseStatusID         INT = NULL  
    ,@CBSequenceNumber       NVARCHAR(13) = NULL  
    ,@CBReasonCode           NVARCHAR(11) = NULL  
    ,@RRReasonCode           NVARCHAR(11) = NULL  
    ,@DateSearchBy           VARCHAR(50) = 'ReportDate'  
    ,@AmountOperator         INT = NULL  
    ,@CBCaseStatusIDNullOnly BIT = 0 -- REMOVE!!!!  
    ,@CBCaseStatusList       VARCHAR(255) = NULL  
    ,@CBCaseNewOnly          BIT = NULL -- set to 1 if you want to find chargeback type 1's that don't have corresponding type 2 or 3 -- REMOVE!!!!  
    ,@RecordType             CHAR(1) = 'B' -- C for Chargebacks, R for Retrievals, B for Both  
    ,@ReferenceNumber        NVARCHAR(26) = NULL  
    ,@CBCaseID               INT = NULL  
    ,@CBCaseUID              UNIQUEIDENTIFIER = NULL  
    ,@ChargebackUID          UNIQUEIDENTIFIER = NULL  
    ,@RetrievalUID           UNIQUEIDENTIFIER = NULL  
    ,@ZID                    INT = NULL  
AS  
    --EXEC dbo.sp_ReportChargebackDetails_Paging1 @FromDate = '11/14/2014', @ToDate = '11/17/2014', @MID = '513484010800464', @PageSize = 500, @SortOrder = 'CARDNUMBER'--SELECT TOP 10 * FROM dbo.BatchData with (nolock) ORDER BY ReportDate DESC  
    SET NOCOUNT ON  
  
    BEGIN  
        BEGIN TRY  
            --BEGIN TRANSACTION --IMPORTANT: If the SP is modifying multiple tables, please use the transactions  
            DECLARE @sql    NVARCHAR(max),  
                    @params NVARCHAR(max)  
  
   IF LOWER(TRIM(@DateSearchBy)) = 'transactiondate'  
   BEGIN  
    SELECT @DateSearchBy = 'TransDate'  
   END  
  
            SET @sql = '   
  
     Declare @OldMID VARCHAR(25)=NULL    
     IF @MID IS NOT NULL              
     SELECT @OldMID = OldMID   
     FROM   SQLP.PrimusPayments.dbo.MIDMigration WITH (nolock)  
     WHERE  NewMID = @MID  
  
     SELECT @OldMID = isnull(@OldMID, -1)       
  
  
     SET @ToDate = DateAdd(day, 1,@ToDate ) --DateAdd(day, 1, @ToDate)  
     SET @ToDate =Convert(datetime,Convert(Varchar,@ToDate,101))  
     SET @FromDate =Convert(datetime,Convert(Varchar,@FromDate,101))  
  
     declare @days_to_respond int  
     set @days_to_respond = 21  
  
     declare @past_date datetime  
     set @past_date = ''1/1/1901''  
    
     CREATE TABLE #CardType    
     (    
      CardTypeID INT    
     )    
    
     IF @CardTypeList Is Not Null  begin  
      INSERT INTO #CardType (CardTypeID)     
      SELECT StrValue FROM dbo.fn_ParseCommaString(@CardTypeList)    
     end  
  
  
     CREATE TABLE #CaseStatus    
     (    
      CaseStatusID INT    
     )    
    
     IF @CBCaseStatusList Is Not Null  begin  
      INSERT INTO #CaseStatus (CaseStatusID)     
      SELECT StrValue FROM dbo.fn_ParseCommaString(@CBCaseStatusList)    
     end  
    
     if @AmountOperator is null begin  
      set @AmountOperator = 3  
     end  
  
  
  
  
  
  
    --SELECT cbc.ID, c.ReportDate AS CBReportDate, r.ReportDate AS RTReportDate, c.TransDate AS CBTransDate, r.TransDate AS RTTransDate,   
    --  cbc.CreatedDate, c.AuthCode, cbt.description AS CBTypeDescription, cbrc.[Name] AS CBReasonCodeName, cbtt.[Name] AS CBTransTypeName,   
    --  cct.name AS CBCardType, rct.name AS RTCardType, c.CBType, c.PaymentTokenID AS CBPaymentTokenID, r.PaymentTokenID AS RTPaymentTokenID,  
    --  c.CBAmount, r.Amount AS RTAmount, cbc.RespondByDate, cbc.CBCaseStatusID, c.CBSequenceNumber, r.RequestID AS RTRequestID,  
    --  CAST(NULL AS VARCHAR(60)) AS CBCardNumberMask, CAST(NULL AS VARCHAR(60)) AS RTCardNumberMask  
      --CAST(NULL AS VARBINARY(20)) AS CBCardNumberHashLast4, CAST(NULL AS VARBINARY(20)) AS RTCardNumberHashLast4  
    SELECT cbc.ID, c.PaymentTokenID AS CBPaymentTokenID, r.PaymentTokenID AS RTPaymentTokenID,  
      CAST(NULL AS VARCHAR(60)) AS CBCardNumberMask, CAST(NULL AS VARCHAR(60)) AS RTCardNumberMask,  
      CAST(NULL AS VARBINARY(20)) AS CBCardNumberHashLast4, CAST(NULL AS VARBINARY(20)) AS RTCardNumberHashLast4,  
      CAST(NULL AS VARBINARY(150)) AS CBCardNumberEnc, CAST(NULL AS VARBINARY(150)) AS RTCardNumberEnc  
    INTO #FinalResult  
    from  
      CBCase cbc with (nolock)  
      Inner JOIN CBCaseStatus cbcs with (nolock) on cbc.cbcasestatusid = cbcs.ID  
      Left JOIN Chargebacks c with (nolock) on cbc.chargebackuid = c.uid  
      Left JOIN ref_CardTypes cct with (nolock) ON c.CardTypeID = cct.ID    
      Left JOIN ref_CBReasonCodes cbrc with (nolock) ON c.CBReasonCode = cbrc.id    
      Left JOIN ref_CBTransTypes cbtt with (nolock) ON c.CBTransType = cbtt.id    
      Left JOIN ref_CBTypes cbt with (nolock) ON c.CBType = cbt.id    
      Left JOIN Chargebacks c1 with (nolock) on c.OrigChargebackUID = c1.UID  
      Left JOIN retrievals r with (nolock) on cbc.retrievaluid = r.uid  
      Left JOIN ref_RetrievalReasons rr with (nolock) on r.ReasonID = rr.name  
      Left JOIN ref_CardTypes rct with (nolock) on r.cardtypeid = rct.id  
      Left JOIN BatchData bd with (nolock) on cbc.BatchDataUID = bd.UID  
    Where 1 = 1 '  
  
            IF @ZID IS NOT NULL  
                SELECT @sql = @sql + 'and Exists (Select ''x'' FROM SQLP.PrimusPayments.dbo.MerchantApps mapps WITH (nolock) Where mapps.SettlePlatformMID = cbc.MerchantID And mapps.ID=@ZID) '  
  
            IF @ChargebackUID IS NOT NULL  
                SELECT @sql = @sql + 'and c.UID = @ChargebackUID '  
  
            IF @RetrievalUID IS NOT NULL  
                SELECT @sql = @sql + 'and r.UID = @RetrievalUID '  
  
            IF @CBCaseID IS NOT NULL  
                SELECT @sql = @sql + 'and cbc.ID = @CBCaseID '  
  
       IF @CBCaseUID IS NOT NULL  
                SELECT @sql = @sql + 'and cbc.UID = @CBCaseUID '  
  
            IF @MID IS NOT NULL  
                SELECT @sql = @sql + 'and cbc.MerchantID IN (@MID,@OldMID) '  
  
            IF @RecordType IS NOT NULL  
                SELECT @sql = @sql + 'and (@RecordType=''B'' or (@RecordType=''C'' and c.uid is not null) or  (@RecordType=''R'' and r.uid is not null)) '  
  
            IF @CardTypeList IS NOT NULL  
                SELECT @sql = @sql + 'and Exists (Select ''x'' From #CardType f Where c.CardTypeID = f.CardTypeID or r.CardTypeID = f.CardTypeID) '  
  
            IF @DataSourceID IS NOT NULL  
                SELECT @sql = @sql + 'and (c.DataSourceID = @DataSourceID or r.DataSourceID = @DataSourceID) '  
  
            IF @AuthCode IS NOT NULL  
                SELECT @sql = @sql + 'and c.AuthCode = @AuthCode '  
  
            IF @ReferenceNumber IS NOT NULL  
                SELECT @sql = @sql + 'and c.ReferenceNumber like ''%'' + @ReferenceNumber + ''%'' '  
  
            IF @AuthSource IS NOT NULL  
                SELECT @sql = @sql + 'and c.AuthSource = @AuthSource '  
  
            IF @CBAmount IS NOT NULL  
                SELECT @sql = @sql + 'and (  
         (@AmountOperator = 1 and (c.CBAmount < @CBAmount or r.amount < @CBAmount))  
         or (@AmountOperator = 2 and (c.CBAmount <= @CBAmount or r.amount <= @CBAmount))  
         or (@AmountOperator = 3 and (c.CBAmount = @CBAmount or r.amount = @CBAmount))  
         or (@AmountOperator = 4 and (c.CBAmount >= @CBAmount or r.amount >= @CBAmount))  
         or (@AmountOperator = 5 and (c.CBAmount > @CBAmount or r.amount > @CBAmount))  
        ) '  
  
            IF @CBTransType IS NOT NULL  
                SELECT @sql = @sql + 'and c.CBTransType = @CBTransType '  
  
            IF @CBType IS NOT NULL  
                SELECT @sql = @sql + 'and c.CBType = @CBType '  
  
            IF @CBCaseStatusID IS NOT NULL  
                SELECT @sql = @sql + 'and cbc.CBCaseStatusID = @CBCaseStatusID '  
  
            IF @CBCaseStatusList IS NOT NULL  
                SELECT @sql = @sql + 'and Exists (Select ''x'' From #CaseStatus sl Where cbc.CBCaseStatusID = sl.CaseStatusID ) '  
  
            IF @CBSequenceNumber IS NOT NULL  
                SELECT @sql = @sql + 'and (c.CBSequenceNumber like ''%'' + @CBSequenceNumber + ''%'' or r.RequestID like ''%'' + @CBSequenceNumber + ''%'') '  
  
            IF @CBReasonCode IS NOT NULL  
                SELECT @sql = @sql + 'and (c.CBReasonCode = @CBReasonCode or r.ReasonID = @RRReasonCode) '  
  
            IF @DateSearchBy IS NOT NULL  
                SELECT @sql = @sql + 'and (  
          (@DateSearchBy = ''ReportDate''   
          and (   
           @FromDate is null   
           or c.ReportDate >= @FromDate  
           or r.ReportDate >= @FromDate  
          )   
          and (  
           @ToDate is null   
           or c.ReportDate < @ToDate  
           or r.ReportDate < @ToDate  
          )  
         )  
         or (@DateSearchBy = ''TransDate''   
          and (   
           @FromDate is null   
           or c.TransDate >= @FromDate  
           or r.TransDate >= @FromDate  
          )   
          and (  
           @ToDate is null   
           or c.TransDate < @ToDate  
           or r.TransDate < @ToDate  
          )  
         )  
         or (@DateSearchBy = ''RespondByDate''   
          and (   
           @FromDate is null   
           or cbc.RespondByDate >= @FromDate  
          )   
          and (  
           @ToDate is null   
           or cbc.RespondByDate < @ToDate  
          )  
         )  
         or (@DateSearchBy = ''CaseDate''   
          and (   
           @FromDate is null   
           or cbc.CreatedDate >= @FromDate  
          )   
          and (  
           @ToDate is null   
           or cbc.CreatedDate < @ToDate  
          )  
         )  
        ) '  
  
            SELECT @sql = @sql + '  
CREATE TABLE #PaymentTokenTemp  
(  
     PaymentTokenID        BIGINT  
     ,CardNumberHash       VARBINARY(20)  
     ,BinListID            INT  
     ,CardTypeID           INT  
     ,CardNumberHashFirst6 VARBINARY(20)  
     ,CardNumberHashLast4  VARBINARY(20)  
     ,CardNumberEnc        VARBINARY(150)  
     ,CardNumber           VARCHAR(60)  
)   
  
  
INSERT INTO #PaymentTokenTemp (PaymentTokenID)  
SELECT CBPaymentTokenID  
FROM   #FinalResult  
GROUP  BY CBPaymentTokenID  
  
EXEC master.dbo.sp_DecryptPaymentTokenTable  
  
UPDATE f  
SET f.CBCardNumberMask = dbo.fn_GetCardMask(pt.CardNumber), f.CBCardNumberHashLast4 = pt.CardNumberHashLast4, f.CBCardNumberEnc = pt.CardNumberEnc  
FROM   #FinalResult f  
LEFT OUTER JOIN #PaymentTokenTemp pt ON f.CBPaymentTokenID = pt.PaymentTokenID  
  
DELETE FROM #PaymentTokenTemp  
  
INSERT INTO #PaymentTokenTemp (PaymentTokenID)  
SELECT RTPaymentTokenID  
FROM   #FinalResult  
GROUP  BY RTPaymentTokenID  
  
EXEC master.dbo.sp_DecryptPaymentTokenTable  
  
UPDATE f  
SET f.RTCardNumberMask = dbo.fn_GetCardMask(pt.CardNumber), f.RTCardNumberHashLast4 = pt.CardNumberHashLast4, f.RTCardNumberEnc = pt.CardNumberEnc  
FROM   #FinalResult f  
LEFT OUTER JOIN #PaymentTokenTemp pt ON f.RTPaymentTokenID = pt.PaymentTokenID  
  
  
  
  
  
  
  
  
  
      
    select * from (  
    
     select   
      isnull(c.uid, r.uid) as ''UID''  
      ,cbc.MerchantID     
      ,isnull(c.ReportDate, r.ReportDate) as ''ReportDate''  
        
        
      ,CASE WHEN isnull(z.CBCardNumberMask, z.RTCardNumberMask) IS NULL   
         THEN ISNULL(c.CardNumberFirst6, '''')   
         + ''******''   
         + ISNULL(c.CardNumberLast4, '''')   
         ELSE isnull(z.CBCardNumberMask, z.RTCardNumberMask)   
       END AS CardNumber  
  
      ,isnull(c.CardTypeID, r.CardTypeID) as ''CardTypeID''  
      ,isnull(z.CBCardNumberEnc, z.RTCardNumberEnc) as ''CardNumberEnc''  
      ,isnull(cbrc.id, rr.name) as ''cbreasoncode''  
      ,isnull(cbrc.name, rr.description) as ''cbreasondesc''  
      ,isnull(c.CBReferenceNumber, '''') as ''CBReferenceNumber''  
      ,isnull(c.CBXReferenceNumber, '''') as ''CBXReferenceNumber''   
      ,isnull(c.CBSequenceNumber, r.requestid) as ''casenumber''  
      ,isnull(c.ReferenceNumber, '''') as ''ReferenceNumber''    
      ,isnull(c.TransDate, r.TransDate) as ''TransDate''     
      ,isnull(c.CBTransType, 0) as ''CBTransType''  
      ,isnull(c.CBType,10) as ''cbtype'' -- 10 is for retrieval  
      ,isnull(c.CBAmount, r.amount) as ''CBAmount''     
      ,isnull(c.TransAmount, 0) as ''TransAmount''     
      ,c.MerchantCategoryCode  
      ,c.AuthSource     
      ,c.AuthCode     
      ,c.FeeAmount     
      ,isnull(c.DataSourceID, r.DataSourceID) as ''DataSourceID''  
      ,isnull(c.SourceReportName, r.SourceReportName) as ''SourceReportName''  
      ,isnull(c.DateCreated, r.DateCreated) as ''DateCreated''  
      ,isnull(c.ChargebackID, 0) as ''ChargebackID''    
      ,isnull(cct.name, rct.name) as ''CardType''     
      ,cbrc.[Name] as ''CBReasonCodeName''   
      ,cbtt.code  as ''CBTransTypeCode''       
      ,cbtt.[Name] as ''CBTransTypeName''    
      ,cbt.description as ''CBTypeDescription''  
        
        
      ,CASE WHEN isnull(z.CBCardNumberMask, z.RTCardNumberMask) IS NULL   
         THEN ISNULL(c.CardNumberFirst6, '''')   
         + ''******''   
         + ISNULL(c.CardNumberLast4, '''')   
         ELSE isnull(z.CBCardNumberMask, z.RTCardNumberMask)   
       END AS CardNo  
        
      ,cbc.ID as [CBCaseID]  
      ,cbc.UID as [CBCaseUID]  
      ,cbc.CBCaseStatusID  
      ,cbc.BatchDataUID  
      ,cbc.AVSResult  
      ,cbc.CVVResult  
      ,cbrc.DaysToRespond  
      ,cbc.RespondByDate  
      ,'''' as [RespondByDate2]   
      ,CONVERT(VARCHAR,DATEADD(day, 10, isnull(c.ReportDate, r.ReportDate)),1) AS ''RecommendedRespondBy''  
      ,isnull(c.CBSequenceNumber, r.requestid) as ''CBSequenceNumber''  
      ,isnull(cbrc.[Description], rr.description) as ''CBReasonCodeDesc''  
    
  
     , case when c.uid is not null then   
         case when exists(   
         select ''x''  
         from   
          Chargebacks z with (nolock)   
         where   
          (c.uid = z.uid and (z.cbtype = 2 or z.cbtype = 3))  
          or ( z.merchantid = c.merchantid and z.origchargebackuid = c.uid)   
         ) then ''N'' else ''Y'' end  
  
          when r.uid is not null then   
         case when not exists(  
         select ''x''  
         from   
          RetrievalsBatchData yrb with (nolock)   
           inner join  
          ChargebacksBatchData ycb with (nolock)  
           on yrb.batchdatauid = ycb.batchdatauid  
         where   
          yrb.RetrievalUID = r.uid  
         )  
         and (  
           (r.requesttype = ''Copy'' Collate SQL_Latin1_General_CP1_CS_AS or r.requesttype = ''IMAGE'')  
           or   
           (r.SourceReportName = ''Merlin'' and isnull(r.RequestID,'''') <> '''' )  
          ) -- merlin  
         then ''Y'' else ''N'' end  
  
          end as ''CanFight''  
  
    
      ,c1.CBSequenceNumber as ''OrigCaseNumber''  
      ,'''' as ''CBAmount2''  
      , case when c.UID is not null then ''C'' else ''R'' end ''RecordType''  
      , cbc.CreatedDate as ''CaseDate''  
      , cbcs.CBCaseStatusName  
      ,ROW_NUMBER()  OVER      
       (      
        ORDER BY     
        Case When @SortDirection = 1 Then        
         Case     
          When @SortOrder = ''REPORTDATE'' Then convert(Varchar,isnull(c.ReportDate, r.ReportDate),20)    
          When @SortOrder = ''TRANSDATE'' Then convert(Varchar,isnull(c.TransDate, r.TransDate),20)      
          When @SortOrder = ''CASEDATE'' Then convert(Varchar,isnull(cbc.CreatedDate, cbc.CreatedDate),20)     
          When @SortOrder = ''AUTHCODE'' Then RIGHT((''000000000000000000'' + CONVERT(VARCHAR(30), c.AuthCode)),18)    
          When @SortOrder = ''CBTYPEDESCRIPTION'' Then cbt.description    
          When @SortOrder = ''CBREASONCODENAME'' Then cbrc.[Name]   
          When @SortOrder = ''CBTransTypeName'' Then cbtt.[Name]       
          When @SortOrder = ''CARDTYPE'' Then isnull(cct.name, rct.name)  
          When @SortOrder = ''CBTYPE'' Then RIGHT((''000000000000000000'' + CONVERT(VARCHAR(30), c.CBType)),18)   
          --When @SortOrder = ''CARDNUMBER'' Then RIGHT((''000000000000000000'' + CONVERT(VARCHAR(30), isnull(c.CardNumber, r.CardNumber))),18)    
            
          When @SortOrder = ''CARDNUMBER'' Then RIGHT((''000000000000000000'' + CONVERT(VARCHAR(30), isnull(z.CBCardNumberMask, z.RTCardNumberMask))),18)    
            
          When @SortOrder = ''CBAMOUNT'' Then RIGHT((''000000000000000000'' + CONVERT(VARCHAR(30), isnull(c.CBAmount, r.amount))),18)    
          When @SortOrder = ''CBAMOUNT2'' Then   
           (case   
            when c.CBType = 1 or c.CBType = 3  then RIGHT((''__________________'' + CONVERT(VARCHAR(30), c.cbamount  )),18)  
            else RIGHT((''000000000000000000'' + CONVERT(VARCHAR(30), c.cbamount )),18)  
           end)  
          When @SortOrder = ''RESPONDBYDATE'' Then convert(Varchar,RespondByDate,20)  
          When @SortOrder = ''CBCaseStatusID'' Then RIGHT((''000000000000000000'' + CONVERT(VARCHAR(30), CBCaseStatusID)),18)   
          When @SortOrder = ''CBSequenceNumber'' Then RIGHT((''000000000000000000'' + CONVERT(VARCHAR(30), isnull(c.CBSequenceNumber, r.requestid))),18)   
          When @SortOrder = ''RESPONDBYDATE2'' Then   
            (case   
           when c.cbtype = 1 then convert(Varchar,coalesce(respondbydate, DateAdd(day, @days_to_respond , isnull(c.DateCreated, r.DateCreated)  )),20)   
           else convert(Varchar,@past_date,20)  
            end)  
          Else convert(Varchar,isnull(c.ReportDate, r.ReportDate),20) End         
        End Desc,     
        Case When @SortDirection = 0 Then         
         Case     
          When @SortOrder = ''REPORTDATE'' Then convert(Varchar,isnull(c.ReportDate, r.ReportDate),20)    
          When @SortOrder = ''TRANSDATE'' Then convert(Varchar,isnull(c.TransDate, r.TransDate),20)      
          When @SortOrder = ''CASEDATE'' Then convert(Varchar,isnull(cbc.CreatedDate, cbc.CreatedDate),20)     
          When @SortOrder = ''AUTHCODE'' Then RIGHT((''000000000000000000'' + CONVERT(VARCHAR(30), c.AuthCode)),18)    
          When @SortOrder = ''CBTYPEDESCRIPTION'' Then cbt.description    
          When @SortOrder = ''CBREASONCODENAME'' Then cbrc.[Name]   
          When @SortOrder = ''CBTransTypeName'' Then cbtt.[Name]       
          When @SortOrder = ''CARDTYPE'' Then isnull(cct.name, rct.name)  
          When @SortOrder = ''CBTYPE'' Then RIGHT((''000000000000000000'' + CONVERT(VARCHAR(30), c.CBType)),18)   
            
          When @SortOrder = ''CARDNUMBER'' Then RIGHT((''000000000000000000'' + CONVERT(VARCHAR(30), isnull(z.CBCardNumberMask, z.RTCardNumberMask))),18)    
  
          When @SortOrder = ''CBAMOUNT'' Then RIGHT((''000000000000000000'' + CONVERT(VARCHAR(30), isnull(c.CBAmount, r.amount))),18)    
          When @SortOrder = ''CBAMOUNT2'' Then   
           (case   
            when c.CBType = 1 or c.CBType = 3  then RIGHT((''__________________'' + CONVERT(VARCHAR(30), c.cbamount  )),18)  
            else RIGHT((''000000000000000000'' + CONVERT(VARCHAR(30), c.cbamount )),18)  
           end)  
          When @SortOrder = ''RESPONDBYDATE'' Then convert(Varchar,RespondByDate,20)  
          When @SortOrder = ''CBCaseStatusID'' Then RIGHT((''000000000000000000'' + CONVERT(VARCHAR(30), CBCaseStatusID)),18)   
          When @SortOrder = ''CBSequenceNumber'' Then RIGHT((''000000000000000000'' + CONVERT(VARCHAR(30), isnull(c.CBSequenceNumber, r.requestid))),18)   
          When @SortOrder = ''RESPONDBYDATE2'' Then   
            (case   
           when c.cbtype = 1 then convert(Varchar,coalesce(respondbydate, DateAdd(day, @days_to_respond , isnull(c.DateCreated, r.DateCreated)  )),20)   
           else convert(Varchar,@past_date,20)  
            end)  
          Else convert(Varchar,isnull(c.ReportDate, r.ReportDate),20) End     
        End ASC    
       )  as rownum    
       , cbc.ChargebackUID as ''ChargebackUID''  
       , cbc.RetrievalUID as ''RetrievalUID''  
       , COUNT(1) OVER() AS ''TotalRecordCount''  
       , case when isnull(bd.formatcode,0) = 1 then bd.TransID else null end as ''TransID''  
       , bd.AuthCode as ''BatchAuthCode''  
       , bd.Avs as ''BatchAvs''  
       , bd.ReportDate as ''BatchReportDate''  
       , bd.TransAmount as ''BatchTransAmount''  
       , bd.TransDateTime as ''BatchTransDateTime''  
       , cbcs.CBCaseStatusNameNice  
       , cbc.[MerchantID] as ''CaseMerchantID''  
         
     from  
      CBCase cbc with (nolock)  
      Inner JOIN #FinalResult z ON cbc.ID = z.ID  
      Inner JOIN CBCaseStatus cbcs with (nolock) on cbc.cbcasestatusid = cbcs.ID  
      Left JOIN Chargebacks c with (nolock) on cbc.chargebackuid = c.uid  
      Left JOIN ref_CardTypes cct with (nolock) ON c.CardTypeID = cct.ID    
      Left JOIN ref_CBReasonCodes cbrc with (nolock) ON c.CBReasonCode = cbrc.id    
      Left JOIN ref_CBTransTypes cbtt with (nolock) ON c.CBTransType = cbtt.id    
      Left JOIN ref_CBTypes cbt with (nolock) ON c.CBType = cbt.id    
      Left JOIN Chargebacks c1 with (nolock) on c.OrigChargebackUID = c1.UID  
      Left JOIN retrievals r with (nolock) on cbc.retrievaluid = r.uid  
      Left JOIN ref_RetrievalReasons rr with (nolock) on r.ReasonID = rr.name  
      Left JOIN ref_CardTypes rct with (nolock) on r.cardtypeid = rct.id  
      Left JOIN BatchData bd with (nolock) on cbc.BatchDataUID = bd.UID        
    Where 1 = 1 AND IsNull(c.IsRDR, 0) = 0 '--And c.CBSequenceNumber Not in (Select distinct ISNULL(CBSequenceNumber, CaseNumber) From PreresolvedDetail)'  
  
            IF @CardNoLastFour IS NOT NULL  
                SELECT @sql = @sql + ' and z.CBCardNumberHashLast4 = dbo.fn_GetHash(@CardNoLastFour) OR z.RTCardNumberHashLast4 = dbo.fn_GetHash(@CardNoLastFour) '  
  
            SELECT @sql = @sql + '  
       )  
       as trans_info  
       WHERE   
       (@CurrentPage Is Null Or rownum BETWEEN (@CurrentPage-1)*@PageSize+1 AND @CurrentPage*@PageSize)   
         
   DROP TABLE #FinalResult, #PaymentTokenTemp  
   '  
  
            --comment  
            --print @sql  
            --return  
            SELECT @params = N'@PageSize Int = 10,@CurrentPage Int = 1,@SortOrder Varchar(50) = '''',@SortDirection int = 0,@FromDate DATETIME= NULL,@ToDate DATETIME= NULL,@MID VARCHAR(25) = NULL,@CardTypeList VARCHAR(100) = NULL,@DataSourceID INT = NULL
,@AuthSource NVARCHAR(10) = NULL,@AuthCode NCHAR(10) = NULL,@CardNoLastFour CHAR(4) = NULL,@CBAmount MONEY = NULL,@CBTransType INT = NULL,@CBType INT = NULL,@CBCaseStatusID int = null,@CBSequenceNumber nvarchar(13) = null,@CBReasonCode nvarchar(11) = null
,@RRReasonCode nvarchar(11) = null,@DateSearchBy varchar(50) = ''ReportDate'',@AmountOperator int = null,@CBCaseStatusIDNullOnly bit = 0,@CBCaseStatusList varchar(255) = null,@CBCaseNewOnly bit = null,@RecordType char(1) = ''C'',@ReferenceNumber NVARCHAR(
26) = NULL,@CBCaseID int = null, @CBCaseUID uniqueidentifier = null ,@ChargebackUID uniqueidentifier = null, @RetrievalUID uniqueidentifier = null, @ZID INT = NULL '  
  
            EXEC sp_executesql  
                @sql,  
                @params,  
                @PageSize,  
                @CurrentPage,  
                @SortOrder,  
                @SortDirection,  
                @FromDate,  
                @ToDate,  
                @MID,  
                @CardTypeList,  
                @DataSourceID,  
                @AuthSource,  
                @AuthCode,  
                @CardNoLastFour,  
                @CBAmount,  
                @CBTransType,  
                @CBType,  
                @CBCaseStatusID,  
                @CBSequenceNumber,  
                @CBReasonCode,  
                @RRReasonCode,  
                @DateSearchBy,  
                @AmountOperator,  
                @CBCaseStatusIDNullOnly,  
                @CBCaseStatusList,  
                @CBCaseNewOnly,  
                @RecordType,  
                @ReferenceNumber,  
                @CBCaseID,  
                @CBCaseUID,  
                @ChargebackUID,  
                @RetrievalUID,  
                @ZID  
        --COMMIT TRANSACTION  
        END TRY  
  
        BEGIN CATCH  
            --Must rollback transaction before error handling to log error  
            --IF ( Xact_state() = -1  
            --      OR Xact_state() = 1 )  
            --  ROLLBACK TRANSACTION  
            DECLARE @databasename  VARCHAR(128),  
                    @procedurename VARCHAR(128),  
                    @linenumber    INT,  
                    @errormessage  NVARCHAR(2000),  
                    @loginname     VARCHAR(128),  
                    @hostname      VARCHAR(128)  
  
            SET @databasename = DB_NAME()  
            SET @procedurename = ISNULL(OBJECT_NAME(@@PROCID), '')  
            SET @linenumber = ERROR_LINE()  
            SET @errormessage = ERROR_MESSAGE()  
            SET @loginname = SUSER_SNAME()  
            SET @hostname = HOST_NAME()  
  
            EXEC SQLP.ServerAdmin.dbo.usp_InsertErrorLog  
                @databasename  = @databasename,  
                @procedurename = @procedurename,  
                @linenumber    = @linenumber,  
                @errormessage  = @errormessage,  
                @loginname     = @loginname,  
                @hostname      = @hostname  
        END CATCH  
    END   
