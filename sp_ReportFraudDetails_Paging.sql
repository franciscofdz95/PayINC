USE [Rawdata]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/******************************************************************************************
-- Procedure:		dbo.sp_ReportFraudDetails_Paging
-- Developer:		Girish Dokhe
-- Description:		This procedure is used to provide data for Fraud Detail report on Insight portal
-- Creation Date:	10/30/2020
--
-- Modification Log:
-- Date			Developer			Comments
-- ----------	----------------	----------------
-- 10/30/2020	Girish Dokhe		PXP-14309 Display Fraud detail report within Insight Portal
-- 12/10/2020	Girish Dokhe		PXP-15487 Ability for user to search fraud data for all card types in Insight
-- 01/03/2024	Jorge Perez			DM-5467: Added column FraudDisputeFeeDate to output for FRAUD DISPUTE FEE DETAIL report
-- 07/08/2026	Francisco Fdz		Removed PaymentToken/Decrypt/CardHash mechanism; now reads CardNumberFirst6/CardNumberLast4 (F6+L4) from FraudDetails.
******************************************************************************************/
ALTER PROCEDURE [dbo].[sp_ReportFraudDetails_Paging]
    @PageSize              INT = 10
    ,@CurrentPage          INT = 1
    ,@SortOrder            VARCHAR(50) = 'FraudPostDate'
    ,@SortDirection        INT = 0
    ,@FromDate             DATETIME
    ,@ToDate               DATETIME
    ,@MID                  VARCHAR(50)
    ,@FraudDescription     VARCHAR(50) = NULL
    --,@FraudTypeID          INT = NULL
    ,@CardTypeList         VARCHAR(100) = NULL
    --,@CardTypeID           INT = NULL
    ,@ARN                  VARCHAR(50) = NULL
    ,@FraudAmt             MONEY = NULL
    ,@CVV2ResponseTypeAuth VARCHAR(50) = NULL
    ,@IssuerCountry        VARCHAR(50) = NULL
    ,@CardNoLastFour       CHAR(4) = NULL
	,@IsFraudDisputeFeePage	BIT = 0
AS
    /*
    EXEC Rawdata.dbo.sp_ReportFraudDetails_Paging
		@PageSize    = 100,
		@CurrentPage = 1,
        @SortOrder = NULL,
		@MID         = '510159390101624',
		@FromDate    = '11/01/2023',
		@ToDate      = '11/15/2023',
		@CardTypeList = '',
		@IsFraudDisputeFeePage = 0

	EXEC Rawdata.dbo.sp_ReportFraudDetails_Paging
		@PageSize    = 100,
		@CurrentPage = 1,
        @SortOrder = NULL,
		@MID         = '510159390101624',
		@FromDate    = '11/01/2023',
		@ToDate      = '11/15/2023',
		@CardTypeList = '',
		@IsFraudDisputeFeePage = 1
    */
    SET XACT_ABORT ON;
    SET NOCOUNT ON;

    BEGIN
        BEGIN TRY
            SET @ToDate =CONVERT(DATETIME, CONVERT(VARCHAR, @ToDate, 101))
            --SET @ToDate = DATEADD(day, 1, @ToDate) --DateAdd(day, 1, @ToDate)
            SET @FromDate =CONVERT(DATETIME, CONVERT(VARCHAR, @FromDate, 101))

            DECLARE @TotalFraudAmount MONEY
            DECLARE @IssuerCountryID INT = 0
            DECLARE @FraudTypeID INT
            DECLARE @sql NVARCHAR(max)
            DECLARE @params NVARCHAR(max)

            IF @FraudDescription IS NOT NULL
                SET @FraudTypeID = CONVERT(INT, @FraudDescription)

			-----------------------------------------------------
			/* Card Types ( VISA, Master Card etc.) */
			-----------------------------------------------------
            CREATE TABLE #CardType
            (
                 CardTypeID INT
            )

            IF @CardTypeList IS NOT NULL
                INSERT INTO #CardType
                            (CardTypeID)
                SELECT StrValue
                FROM   dbo.fn_ParseCommaString(@CardTypeList)

			-----------------------------------------------------
			/* Country Codes  */
			-----------------------------------------------------
            CREATE TABLE #CountryCodes
            (
                 CountryID INT
            )

			-----------------------------------------------------
			/* Merchant Information  */
			-----------------------------------------------------
            DECLARE @OldMerchantMid VARCHAR(25)=NULL
			DECLARE @MerchantID VARCHAR(50) = NULL

            SELECT @OldMerchantMid = OldMID
            FROM   SQLP.PrimusPayments.dbo.MIDMigration WITH (nolock)
            WHERE  NewMID = @MID

            SELECT @OldMerchantMid = isnull(@OldMerchantMid, -1)
			SET @MerchantID = LEFT(@MID,LEN(@MID) - 1)

			-----------------------------------------------------
			/* Payment Token  */
			-----------------------------------------------------
			SELECT a.UID
                ,a.CardNumberFirst6
                ,a.CardNumberLast4
			INTO #FinalResult
			FROM   dbo.FraudDetails a
					INNER JOIN RawData..ref_CardTypes c ON a.CardTypeID = c.ID
			WHERE  MerchantID IN (@MID)
					AND CASE @IsFraudDisputeFeePage
							WHEN 0 THEN a.FraudPostDate
							ELSE CAST(a.DateCreated as DATE) 
						END >= @FromDate
					AND CASE @IsFraudDisputeFeePage  
							WHEN 0 THEN a.FraudPostDate
							ELSE CAST(a.DateCreated as DATE)
						END <= @ToDate

            SELECT a.UID
                   ,a.FraudPostDate
                   ,a.MerchantID
                   ,a.ARN
                   ,a.CardTypeID
                   ,c.description                           AS cardtype
                   ,a.FraudAmt
                   ,a.FraudTypeID
                   ,b.FraudDescription
                   ,a.PurchDate
                   ,a.AVSResultCodeAuth
                   --,dbo.fn_getCardMask(a.CardNumber)         AS cardnumber
                   ,a.CardNumberFirst6 + '******' + a.CardNumberLast4 AS cardnumber
                   ,a.CVV2ResponseTypeAuth
                   ,d.Country
                   ,a.CardNumberLast4
                   ,ROW_NUMBER()
                        OVER (
                            ORDER BY a.FraudPostDate DESC ) AS rownum
                   ,COUNT(1)
                        OVER()                              AS totalrecordcount
				   ,DateCreated AS [FraudDisputeFeeDate]
            INTO   #FraudDetailsTemp
            FROM   dbo.FraudDetails a WITH(nolock)
                   INNER JOIN #FinalResult z ON a.UID = z.UID
                   LEFT JOIN dbo.REF_FraudTypes b WITH(nolock) ON a.FraudTypeID = b.FraudTypeID
                   LEFT JOIN RawData..ref_CardTypes c WITH(nolock) ON a.CardTypeID = c.ID
                   LEFT JOIN Rawdata..REF_ISO_Currency_Codes d WITH(nolock) ON d.CountryID = a.IssuerCountryID
            WHERE  MerchantID IN (@MID, @OldMerchantMid, @MerchantID)
                   AND (@FromDate IS NULL
                         OR a.FraudPostDate >= @FromDate)
                   AND (@ToDate IS NULL
                         OR a.FraudPostDate <= @ToDate)
                   AND (@CardTypeList IS NULL
                         OR @CardTypeList = ''
                         OR EXISTS (SELECT 'x'
                                    FROM   #CardType f
                                    WHERE  a.CardTypeID = f.CardTypeID))
                   AND (@FraudDescription IS NULL
                         OR a.FraudTypeID = @FraudTypeID)
                   AND (@ARN IS NULL
                         OR a.ARN = @ARN)
                   AND (@FraudAmt IS NULL
                         OR a.FraudAmt = @FraudAmt)
                   AND (@CVV2ResponseTypeAuth IS NULL
                         OR a.CVV2ResponseTypeAuth = @CVV2ResponseTypeAuth)
                   AND (@IssuerCountry IS NULL
                         OR d.Country = @IssuerCountry)
                   AND (@CardNoLastFour IS NULL
                         OR a.CardNumberLast4 = @CardNoLastFour)

       
            SELECT @TotalFraudAmount = SUM(FraudAmt)
            FROM   #FraudDetailsTemp

            -------------------------------------------------------------------------------------------
			/* Output */
			-------------------------------------------------------------------------------------------

            SELECT UID
                   ,FraudPostDate
                   ,MerchantID
                   ,ARN
                   ,CardTypeID
                   ,cardtype
                   ,FraudAmt
                   ,FraudTypeID
                   ,FraudDescription
                   ,PurchDate
                   ,AVSResultCodeAuth
                   ,cardnumber
                   ,CVV2ResponseTypeAuth
                   ,Country
                   ,CardNumberLast4
                   ,rownum
                   ,totalrecordcount
                   ,@TotalFraudAmount AS totalfraudamount
				   ,[FraudDisputeFeeDate]
            FROM   #FraudDetailsTemp
            WHERE  (rownum BETWEEN (@CurrentPage - 1) * @PageSize + 1 AND @CurrentPage * @PageSize)

            DROP TABLE #CardType, #CountryCodes, #FraudDetailsTemp  
            DROP TABLE #FinalResult 

        END TRY

        BEGIN CATCH
            --Must rollback transaction before error handling to log error
            --IF Xact_state() <> 0
            --  ROLLBACK TRANSACTION;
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

            SET XACT_ABORT OFF;
        END CATCH
    END