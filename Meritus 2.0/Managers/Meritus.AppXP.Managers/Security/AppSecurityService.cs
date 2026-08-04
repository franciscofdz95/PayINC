using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Meritus.Logging;
using Meritus.Security;
using Meritus.AppXP.Apps;

namespace Meritus.AppXP.Security
{
    public class AppSecurityService : ApplicationService
    {
        private const int MAX_ATTEMPTS = 10;
        protected IUserRepository _UserRepository = null;
        
        public AppSecurityService(IApplicationRepository repository, ILogging log) : base(repository, log)
        {
            this._UserRepository = new UserRepository(log);
        }

        public IUserRepository UserRepository
        {
            set
            {
                this._UserRepository = value;
            }
        }

        public Application VerifyAppPin(int partnerId, int appId, string pin)
        {
            Application app = null;

            try
            {
                this._Log.InfoFormat("Retrieving authenticated Application [ID={0}] from the database......", appId);

                //see if the app exists in the database
                app = this.GetApplication(appId);

                if (app == null)
                {
                    //throw AppSecurityException, app id provided does not exist. don't be too descriptive with the error message
                    //we don;t want to reveal too much information to the end user. the error code should help us debug if we
                    //get a call
                    throw new AppSecurityException("Application PIN verification failed", AppSecurityError.AppDoesNotExist.GetHashCode());
                }

                if (app.PinAttempts + 1 > MAX_ATTEMPTS)
                {
                    //max attempts exceeded throw exception
                    throw new AppSecurityException("Max attempts on Application PIN verification exceeded", AppSecurityError.MaxAttemptsExceeded.GetHashCode());
                }

                if (!app.VerifyPIN(pin))
                {
                    //invalid pin, update the failed attempts and throw appsecurity exception
                    app.PinAttempts++;
                    this._Repository.SaveApp(app);

                    throw new AppSecurityException("Invalid Application PIN", AppSecurityError.InvalidPin.GetHashCode());
                }
                else if (app.PinAttempts > 0)
                {
                    //reset failed attempts to 0 if it's greater than 0
                    app.PinAttempts = 0;
                    this._Repository.SaveApp(app);
                }
            }
            catch (AppException ex)
            {
                throw ex;
            }
            catch (AppSecurityException ex)
            {
                throw ex;
            }
            catch (Exception ex)
            {
                //for all other exceptions, log and throw
                this._Log.ErrorFormat("A {2} was thrown in AppSecurityService.VerifyPin while verifying Application PIN [ID={0}]: {1}", appId, ex.Message, ex.GetType().Name);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new AppSecurityException("Failed to verify Application PIN.", AppSecurityError.PinVerificationFailed.GetHashCode());
            }

            return app;
        }

        public Application VerifyPartnerApp(int partnerId, int appId, string login, string password)
        {
            Application app = null;

            try
            {
                //first we authenticate the partner login
                User user = this._UserRepository.Login(login, password, UserType.SalesPartner);

                if (user != null)
                {
                    //login successful, now check to see if app exists
                    app = this.GetApplication(appId);

                    if (app == null)
                    {
                        //app doesn't exist throw exception
                        throw new AppSecurityException("Partner verification failed", AppSecurityError.AppDoesNotExist.GetHashCode());
                    }

                    app.Mode = ApplicationMode.IsPartner;
                }
                else
                {
                    //login failed
                    throw new AppSecurityException("Login and/or password is incorrect.", AppSecurityError.InvalidPartnerLogin.GetHashCode());
                }
            }
            catch (SecurityException ex)
            {
                throw ex;
            }
            catch (ApplicationException ex)
            {
                throw ex;
            }
            catch (Exception ex)
            {
                //for all other exceptions, log and throw
                this._Log.ErrorFormat("A {2} was thrown in AppSecurityService.VerifyPartnerApp while verifying Partner [ID={0}]: {1}", appId, ex.Message, ex.GetType().Name);
                this._Log.FatalFormat("Stack Trace: {0}", ex.StackTrace);

                throw new AppSecurityException("Failed to verify Partner.", AppSecurityError.PartnerVerificationFailed.GetHashCode());
            }

            return app;
        }

    }
}
