
CREATE PROCEDURE [dbo].[usp_GetAuditErrorCount]
    @UserId VARCHAR(20) = '',
    @StartDate DATE,
    @EndDate DATE
AS
BEGIN
    SET NOCOUNT ON;

    -- Day-wise error count between @StartDate and @EndDate
    WITH ListDates AS (
        SELECT CONVERT(VARCHAR, @StartDate, 101) AS ErrorDate
        UNION ALL
        SELECT CONVERT(VARCHAR, DATEADD(DAY, 1, ErrorDate), 101)
        FROM ListDates
        WHERE CONVERT(DATE, ErrorDate, 101) < @EndDate
    ),
    CTE_Error AS (
        SELECT  
            CONVERT(VARCHAR, a.AuditCompletedDate, 101) AS AuditDate,
            COUNT(*) AS ErrorCount
        FROM 
            Provider_Auditinfo a
        INNER JOIN 
            Provider_AuditParametersinfo p ON a.AuditInfolD = p.AuditInfolD
        WHERE 
            a.IsCompleted = 1
            AND p.AuditParameterError = 1
            AND CONVERT(DATE, a.AuditCompletedDate) BETWEEN @StartDate AND @EndDate
            AND (@UserId = '' OR a.Audit_UserID = @UserId)
        GROUP BY 
            CONVERT(VARCHAR, a.AuditCompletedDate, 101)
    )
    SELECT 
        l.ErrorDate,
        ISNULL(e.ErrorCount, 0) AS ErrorCount
    FROM 
        ListDates l
    LEFT JOIN 
        CTE_Error e ON l.ErrorDate = e.AuditDate
    ORDER BY 
        l.ErrorDate
END
GO
/****** Object:  StoredProcedure [dbo].[usp_GetAuditErrorPercentage]    Script Date: 06-08-2025 13:21:54 ******/

CREATE PROCEDURE [dbo].[usp_GetAuditErrorPercentage]
    @UserId VARCHAR(20) = '',
    @StartDate DATE,
    @EndDate DATE
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Year INT = DATEPART(YEAR, @StartDate);
    DECLARE @Month INT = DATEPART(MONTH, @StartDate);

    -- Generate 6 weekly ranges for the selected month
    WITH WeekDates AS (
        SELECT 
            ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS WeekCount,
            DATEADD(DAY, (ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) - 1) * 7, DATEFROMPARTS(@Year, @Month, 1)) AS WeekStart,
            DATEADD(DAY, (ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) * 7 - 1), DATEFROMPARTS(@Year, @Month, 1)) AS WeekEnd
        FROM master.dbo.spt_values
        WHERE type = 'P' AND number <= 6
    ),

    -- Count audits completed each day
    CTE_Case AS (
        SELECT 
            CONVERT(VARCHAR, a.AuditCompletedDate, 101) AS AuditCompletedDate,
            COUNT(DISTINCT a.AuditInfolD) AS CaseAudited
        FROM 
            Provider_Auditinfo a
        WHERE 
            a.IsCompleted = 1
            AND (@UserId = '' OR @UserId IS NULL OR a.Audit_UserID = @UserId)
            AND CONVERT(VARCHAR, a.AuditCompletedDate, 101) BETWEEN @StartDate AND @EndDate
        GROUP BY 
            CONVERT(VARCHAR, a.AuditCompletedDate, 101)
    ),

    -- Count audits with errors each day
    CTE_Error AS (
        SELECT 
            CONVERT(VARCHAR, a.AuditCompletedDate, 101) AS AuditCompletedDate,
            COUNT(p.AuditParameterError) AS ErrorCount
        FROM 
            Provider_Auditinfo a
        INNER JOIN 
            Provider_AuditParametersinfo p ON a.AuditInfolD = p.AuditInfolD
        WHERE 
            a.IsCompleted = 1 
            AND p.AuditParameterError = 1 
            AND (@UserId = '' OR @UserId IS NULL OR a.Audit_UserID = @UserId)
            AND CONVERT(VARCHAR, a.AuditCompletedDate, 101) BETWEEN @StartDate AND @EndDate
        GROUP BY 
            CONVERT(VARCHAR, a.AuditCompletedDate, 101)
    ),

    CombinedData AS (
        SELECT 
            w.WeekCount,
            w.WeekStart,
            w.WeekEnd,
            SUM(c.CaseAudited) AS WeekCases,
            SUM(e.ErrorCount) AS WeekErrors
        FROM 
            WeekDates w
        LEFT JOIN 
            CTE_Case c ON CONVERT(VARCHAR, c.AuditCompletedDate, 101) BETWEEN w.WeekStart AND w.WeekEnd
        LEFT JOIN 
            CTE_Error e ON e.AuditCompletedDate = c.AuditCompletedDate
        WHERE 
            MONTH(w.WeekStart) = @Month OR MONTH(w.WeekEnd) = @Month
        GROUP BY 
            w.WeekCount, w.WeekStart, w.WeekEnd
    )

    -- Final output with US date format
    SELECT 
        'Week ' + CAST(WeekCount AS VARCHAR) AS Week,
        CASE 
            WHEN ISNULL(WeekCases * 11, 0) = 0 THEN 0
            ELSE 
                CAST(
                    ROUND(
                        ((WeekCases * 11.0) - ISNULL(WeekErrors, 0)) * 100.0 / (WeekCases * 11.0), 
                        2
                    ) AS DECIMAL(5,2)
                )
        END AS ErrorPercentage
    FROM 
        CombinedData
    ORDER BY 
        WeekCount;
END
GO
/****** Object:  StoredProcedure [dbo].[usp_GetErrorCategorySummary]    Script Date: 06-08-2025 13:21:54 ******/

CREATE PROCEDURE [dbo].[usp_GetErrorCategorySummary]
    @UserId VARCHAR(20) = '',
    @StartDate DATE,
    @EndDate DATE
AS
BEGIN
    SET NOCOUNT ON;

    -- Step 1: Pre-filter error audit rows
    WITH FilteredErrors AS (
        SELECT 
            p.AuditInfolD,
            p.AuditParameterID,
            p.AuditParameterError
        FROM 
            Provider_AuditParametersinfo p
        INNER JOIN 
            Provider_Auditinfo a ON a.AuditInfolD = p.AuditInfolD
        WHERE
            a.IsCompleted = 1
            AND CONVERT(DATE, a.AuditCompletedDate) BETWEEN @StartDate AND @EndDate
            AND (@UserId = '' OR a.Audit_UserID = @UserId)
    )
    SELECT  
        m.ProviderMasterTypeDescription,  
        SUM(CASE WHEN f.AuditParameterError = 1 THEN 1 ELSE 0 END) AS ErrorCount
    FROM 
        ProviderMasterInfo m
    LEFT JOIN 
        FilteredErrors f ON m.ProviderMasterTypeID = f.AuditParameterID
    WHERE 
        m.ProviderMasterTypeID > 3
    GROUP BY 
        m.ProviderMasterTypeDescription
    ORDER BY 
        m.ProviderMasterTypeDescription ASC;
END
GO
/****** Object:  StoredProcedure [dbo].[uspChartPsvCheckInfo]    Script Date: 06-08-2025 13:21:54 ******/

CREATE PROC [dbo].[uspChartPsvCheckInfo]       
(      
  @UserId varchar(20),      
  @FROMDATE varchar(10),      
  @TODATE varchar(10)      
)       
AS       
BEGIN       
  DECLARE @UserType varchar(50);      
      
  SELECT @UserType = UserType FROM Agent_Master WHERE Agent_ID = (SELECT Agent_ID FROM LoginUsers WHERE UserId = @UserId)       
  IF(@UserType = 'Supervisor')       
  BEGIN      
    SET @UserId = '100'      
  END      
      
 SELECT    
   CASE ProviderMasterTypeDescription  
  WHEN 'StateApplicationForm' THEN 'State Application Form'  
  WHEN 'SubmittedDocuments' THEN 'Submitted Documents'  
  WHEN 'AlreadyCredIn24Months' THEN 'Already Cred In 24 Months'  
  WHEN 'NPDBCheck' THEN 'NPDB Check'  
  WHEN 'FederalStateOIG' THEN 'Federal State OIG'  
  WHEN 'SAM' THEN 'SAM'  
  WHEN 'StateLicenseVerification' THEN 'State License Verification'  
  WHEN 'DEARegistration' THEN 'DEA Registration'  
  WHEN 'BoardCertificationVerification' THEN 'Board Certification Verification'  
  WHEN 'EducationVerification' THEN 'Education Verification'  
  WHEN 'MedicareOptOutQuery' THEN 'Medicare Opt Out Query'  
  ELSE ProviderMasterTypeDescription -- fallback  
   END AS ProviderMasterTypeDescription  
 FROM dbo.ProviderMasterInfo  
 WHERE ProviderMasterTypeID NOT IN (1, 2, 3)    
  SELECT ProviderMasterDataDescription FROM ProviderMasterDataInfo WHERE ProviderMasterTypeID = 4      
      
  SELECT     
  SUM(CASE WHEN StateApplicationForm = 'Verified' THEN 1 ELSE 0 END) AS StateApplicationForm,    
  SUM(CASE WHEN SubmittedDocuments = 'Verified' THEN 1 ELSE 0 END) AS SubmittedDocuments,    
  SUM(CASE WHEN AlreadyCredin24Months = 'Verified' THEN 1 ELSE 0 END) AS AlreadyCredIn24Months,    
  SUM(CASE WHEN NPDB_Check = 'Verified' THEN 1 ELSE 0 END) AS NPDB_Check,    
  SUM(CASE WHEN Federal_StateOIG = 'Verified' THEN 1 ELSE 0 END) AS Federal_StateOlG,    
  SUM(CASE WHEN SAM = 'Verified' THEN 1 ELSE 0 END) AS SAM,    
  SUM(CASE WHEN StateLicenseVerification = 'Verified' THEN 1 ELSE 0 END) AS StateLicenseVerification,    
  SUM(CASE WHEN DEA_Registration = 'Verified' THEN 1 ELSE 0 END) AS DEA_Registration,    
  SUM(CASE WHEN BoardCertificationVerification = 'Verified' THEN 1 ELSE 0 END) AS BoardCertificationVerification,    
  SUM(CASE WHEN EducationVerification = 'Verified' THEN 1 ELSE 0 END) AS EducationVerification,    
  SUM(CASE WHEN MedicareOptOutQuery = 'Verified' THEN 1 ELSE 0 END) AS MedicareOptOutQuery    
 FROM    
  ProviderInformation    
 WHERE    
  Is_Active = 1    
  AND ((@userid = '100' AND 1=1) OR (@userid != '100' AND userid = @userid))    
  AND CAST(ProviderApplicationSubmitDate AS DATE) BETWEEN CONVERT(DATE, @FROMDATE, 110) AND CONVERT(DATE, @TODATE, 110)      
      
 UNION ALL    
    
  SELECT     
  SUM(CASE WHEN StateApplicationForm = 'Pending' THEN 1 ELSE 0 END) AS StateApplicationForm,    
  SUM(CASE WHEN SubmittedDocuments = 'Pending' THEN 1 ELSE 0 END) AS SubmittedDocuments,    
  SUM(CASE WHEN AlreadyCredin24Months = 'Pending' THEN 1 ELSE 0 END) AS AlreadyCredIn24Months,    
  SUM(CASE WHEN NPDB_Check = 'Pending' THEN 1 ELSE 0 END) AS NPDB_Check,    
  SUM(CASE WHEN Federal_StateOIG = 'Pending' THEN 1 ELSE 0 END) AS Federal_StateOlG,    
  SUM(CASE WHEN SAM = 'Pending' THEN 1 ELSE 0 END) AS SAM,    
  SUM(CASE WHEN StateLicenseVerification = 'Pending' THEN 1 ELSE 0 END) AS StateLicenseVerification,    
  SUM(CASE WHEN DEA_Registration = 'Pending' THEN 1 ELSE 0 END) AS DEA_Registration,    
  SUM(CASE WHEN BoardCertificationVerification = 'Pending' THEN 1 ELSE 0 END) AS BoardCertificationVerification,    
  SUM(CASE WHEN EducationVerification = 'Pending' THEN 1 ELSE 0 END) AS EducationVerification,    
  SUM(CASE WHEN MedicareOptOutQuery = 'Pending' THEN 1 ELSE 0 END) AS MedicareOptOutQuery    
 FROM    
  ProviderInformation    
 WHERE    
  Is_Active = 1    
  AND ((@userid = '100' AND 1=1) OR (@userid != '100' AND userid = @userid))    
  AND CAST(ProviderApplicationSubmitDate AS DATE) BETWEEN CONVERT(DATE, @FROMDATE, 110) AND CONVERT(DATE, @TODATE, 110)    
     
 UNION ALL    
      
  SELECT    
  SUM(CASE WHEN StateApplicationForm = 'Red Flag' THEN 1 ELSE 0 END) AS StateApplicationForm,    
  SUM(CASE WHEN SubmittedDocuments = 'Red Flag' THEN 1 ELSE 0 END) AS SubmittedDocuments,    
  SUM(CASE WHEN AlreadyCredin24Months = 'Red Flag' THEN 1 ELSE 0 END) AS AlreadyCredIn24Months,    
  SUM(CASE WHEN NPDB_Check = 'Red Flag' THEN 1 ELSE 0 END) AS NPDB_Check,    
  SUM(CASE WHEN Federal_StateOIG = 'Red Flag' THEN 1 ELSE 0 END) AS Federal_StateOlG,    
  SUM(CASE WHEN SAM = 'Red Flag' THEN 1 ELSE 0 END) AS SAM,    
  SUM(CASE WHEN StateLicenseVerification = 'Red Flag' THEN 1 ELSE 0 END) AS StateLicenseVerification,    
  SUM(CASE WHEN DEA_Registration = 'Red Flag' THEN 1 ELSE 0 END) AS DEA_Registration,    
  SUM(CASE WHEN BoardCertificationVerification = 'Red Flag' THEN 1 ELSE 0 END) AS BoardCertificationVerification,    
  SUM(CASE WHEN EducationVerification = 'Red Flag' THEN 1 ELSE 0 END) AS EducationVerification,    
  SUM(CASE WHEN MedicareOptOutQuery = 'Red Flag' THEN 1 ELSE 0 END) AS MedicareOptOutQuery    
 FROM    
  ProviderInformation    
 WHERE    
  Is_Active = 1    
  AND ((@userid = '100' AND 1=1) OR (@userid != '100' AND userid = @userid))    
  AND CAST(ProviderApplicationSubmitDate AS DATE) BETWEEN CONVERT(DATE, @FROMDATE, 110) AND CONVERT(DATE, @TODATE, 110)    
     
 UNION ALL    
       
  SELECT    
  SUM(CASE WHEN StateApplicationForm = 'Followup with Provider' THEN 1 ELSE 0 END) AS StateApplicationForm,    
  SUM(CASE WHEN SubmittedDocuments = 'Followup with Provider' THEN 1 ELSE 0 END) AS SubmittedDocuments,    
  SUM(CASE WHEN AlreadyCredin24Months = 'Followup with Provider' THEN 1 ELSE 0 END) AS AlreadyCredIn24Months,    
  SUM(CASE WHEN NPDB_Check = 'Followup with Provider' THEN 1 ELSE 0 END) AS NPDB_Check,    
  SUM(CASE WHEN Federal_StateOIG = 'Followup with Provider' THEN 1 ELSE 0 END) AS Federal_StateOlG,    
  SUM(CASE WHEN SAM = 'Followup with Provider' THEN 1 ELSE 0 END) AS SAM,    
  SUM(CASE WHEN StateLicenseVerification = 'Followup with Provider' THEN 1 ELSE 0 END) AS StateLicenseVerification,    
  SUM(CASE WHEN DEA_Registration = 'Followup with Provider' THEN 1 ELSE 0 END) AS DEA_Registration,    
  SUM(CASE WHEN BoardCertificationVerification = 'Followup with Provider' THEN 1 ELSE 0 END) AS BoardCertificationVerification,    
  SUM(CASE WHEN EducationVerification = 'Followup with Provider' THEN 1 ELSE 0 END) AS EducationVerification,    
  SUM(CASE WHEN MedicareOptOutQuery = 'Followup with Provider' THEN 1 ELSE 0 END) AS MedicareOptOutQuery    
 FROM    
  ProviderInformation    
 WHERE    
  Is_Active = 1    
  AND ((@userid = '100' AND 1=1) OR (@userid != '100' AND userid = @userid))    
  AND CAST(ProviderApplicationSubmitDate AS DATE) BETWEEN CONVERT(DATE, @FROMDATE, 110) AND CONVERT(DATE, @TODATE, 110)       
END
GO

CREATE PROC [dbo].[uspCheckUserCred]  
(  
 @pUserId varchar(100),  
 @pPwd varchar(20)   
)  
As  
Begin  
 Declare @status bit;  
 Declare @description varchar(50);  
 Declare @agentId bigint;  
 Declare @firstName varchar(100), @middleName varchar(50), @lastName varchar(50), @emailId varchar(50),@user_Type varchar(20), @userType varchar(20), @active bit;  
 --Select @firstName = '', @middleName = '', @lastName = '';  
  
 Select @agentId=Agent_ID, @userType=User_Type from [dbo].[LoginUsers] Where UserId=@pUserId And [Pwd]=@pPwd;  
  
 If Exists (Select 1 from [dbo].[LoginUsers] Where UserId=@pUserId And [Pwd]=@pPwd and [Active] = 1)  
 Begin  
  Set @status = 1;   
  Set @description = 'User validated';  
  If (@agentId > 0)  
  Begin  
   Select @firstName = A.FirstName, @middleName = A.MiddleName, @lastName = A.LastName, @user_Type=A.UserType, @emailId = A.Email, 
	@active = L.Active, @agentId=A.Agent_ID, @userType=L.User_Type
	 From dbo.Agent_Master A INNER JOIN LoginUsers L ON A.Agent_ID = L.Agent_ID Where L.UserId=@pUserId;  
  End  
 End  
 Else  
 Begin  
  Set @status = 0;   
  Set @description = 'UserId and/or Password not correct';  
 End  
  
 Select @status As [Status], @description As [Description], @firstName As FirstName, @middleName As MiddleName, @lastName As LastName, @emailId As EmailId,   
 @userType As UserType, @user_Type as UserRole, @agentId as Agent_ID, @active as [Active];  
End  
  
GO

 CREATE PROC [dbo].[uspCheckUserPassword]
 (
	@UserName  varchar(50),
	@Password varchar(50),
	@IsValid BIT OUTPUT
 )
 AS
 BEGIN
	SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1
        FROM LoginUsers
        WHERE UserId = @UserName AND Pwd = @Password
    )
    BEGIN
        SET @IsValid = 1
    END
    ELSE
    BEGIN
        SET @IsValid = 0
    END
 END
GO

CREATE Procedure [dbo].[uspGetAgentInfo]
(
	@pAgentID varchar(20) NULL,
	@pWhere varchar(1000) NULL
)
As
Begin
	If (@pAgentID IS NOT NULL AND TRIM(@pAgentID)<>'')
	Begin
		Select * From dbo.Agent_Master Where Agent_ID=@pAgentID;
	End
	Else If (@pWhere IS NOT NULL AND TRIM(@pWhere)<>'')
	Begin
		Declare @pSQL nvarchar(max);
		Set @pSQL = 'Select * From dbo.Agent_Master Where ' + @pWhere;
		EXECUTE sp_executesql @pSQL;
	End
	Else
	Begin
		Select * From dbo.Agent_Master;
	End
End

GO

CREATE PROC [dbo].[uspGetAllUsers]      
AS      
BEGIN      
   SELECT 
		LU.UserId,
		CONCAT(AM.FirstName, 
			   CASE WHEN AM.MiddleName IS NOT NULL AND AM.MiddleName <> '' THEN ' ' + AM.MiddleName ELSE '' END,
			   ' ',
			   AM.LastName) AS UserName,
		AM.Email,
		STRING_AGG(R.RoleName, ', ') AS Roles,
		LU.Active AS IsActive
	FROM LoginUsers LU
	LEFT JOIN Agent_Master AM ON LU.Agent_ID = AM.Agent_ID
	LEFT JOIN UserRoles UR ON LU.ID = UR.UserID
	LEFT JOIN Roles R ON UR.RoleID = R.RoleID
	WHERE AM.UserType NOT IN ('Supervisor with QA','Stakeholder','Project Owner','Manager','Agent')
		GROUP BY 
			LU.UserId,
			AM.FirstName, AM.MiddleName, AM.LastName,
			AM.Email,
			LU.ID,
			LU.Active
		ORDER BY LU.UserId;	
END
GO

CREATE PROC [dbo].[uspGetApplicationStatusChartData]    
(    
    @UserId varchar(20),    
    @FROMDATE varchar(10),    
    @TODATE varchar(10)    
)    
AS    
BEGIN    
    DECLARE @UserType varchar(50);    
    
    SELECT @UserType = UserType    
    FROM Agent_Master    
    WHERE Agent_ID = (SELECT Agent_ID FROM LoginUsers WHERE UserId = @UserId);    
    
    IF(@UserType = 'Supervisor')    
    BEGIN    
    SELECT     
    m.ProviderMasterDataDescription,     
    COUNT(p.ApplicationStatus) AS COUNT    
   FROM     
    dbo.ProviderMasterDataInfo m    
   LEFT JOIN     
    ProviderInformation p     
    ON m.ProviderMasterDataDescription = p.ApplicationStatus    
    AND CAST(p.ProviderApplicationSubmitDate AS DATE) BETWEEN CONVERT(DATE, @FROMDATE, 110) AND CONVERT(DATE, @TODATE, 110)    
   WHERE     
    m.ProviderMasterTypeID = 3     
   GROUP BY     
    m.ProviderMasterDataDescription    
   ORDER BY     
    m.ProviderMasterDataDescription;    
 END   
 ELSE  
 BEGIN  
  SELECT     
   m.ProviderMasterDataDescription,     
   COUNT(p.ApplicationStatus) AS COUNT    
  FROM     
   dbo.ProviderMasterDataInfo m    
  LEFT JOIN     
   ProviderInformation p     
   ON m.ProviderMasterDataDescription = p.ApplicationStatus    
   AND CAST(p.ProviderApplicationSubmitDate AS DATE) BETWEEN CONVERT(DATE, @FROMDATE, 110) AND CONVERT(DATE, @TODATE, 110)    
   AND (p.USERID = @UserId)    
  WHERE     
   m.ProviderMasterTypeID = 3 and p.ApplicationStatus not in ('Submitted for Credentialing', 'Credentialing Approved', 'Credentialing Rejected', 'Provider    
  is not Responding')    
  GROUP BY     
   m.ProviderMasterDataDescription    
  ORDER BY     
   m.ProviderMasterDataDescription;   
 END  
END 
GO
/****** Object:  StoredProcedure [dbo].[uspGetApplicationStatuses]    Script Date: 06-08-2025 13:21:54 ******/
ALTER PROC [dbo].[uspGetApplicationStatuses]  
AS  
BEGIN  
 SELECT ProviderMasterDataID AS ID, ProviderMasterDataDescription AS APPLICATIONTYPES  
  FROM ProviderMasterDataInfo   
   WHERE ProviderMasterTypeID = 3 AND ProviderMasterDataID NOT IN (1) 
    ORDER BY ProviderMasterDataDescription ASC  
END
GO

ALTER proc [dbo].[uspGetApplicationSubmitMonthlyReport]      
(      
 @DateFrom varchar(30),      
 @DateTo varchar(30),  
 @UserId varchar(20) = ''  
)      
AS      
Begin  
   
 IF(@UserId = '')  
 BEGIN  
   select ProviderName, ProviderType,ProviderNPI, ProviderContact, ProviderEmailID, ProviderApplicationSubmitDate,RequestType, ApplicationStatus,       
   StateApplicationForm, SubmittedDocuments, AlreadyCredIn24Months, NPDB_Check, Federal_StateOIG, SAM, StateLicenseVerification, DEA_Registration,       
   BoardCertificationVerification, EducationVerification, MedicareOptOutQuery, InitialRequestDate, FollowUp1, FollowUp2, FollowUp3, CommitteeSubmitDate,       
   CommitteeDecisionDate, Comments, USERID from dbo.ProviderInformation where Is_Active=1   
   and CONVERT(DATE, ProviderApplicationSubmitDate, 110) between CONVERT(DATE, @DateFrom, 110) AND CONVERT(DATE, @DateTo, 110);  
    END  
    ELSE  
    BEGIN  
   select ProviderName, ProviderType,ProviderNPI, ProviderContact, ProviderEmailID, ProviderApplicationSubmitDate,RequestType, ApplicationStatus,       
   StateApplicationForm, SubmittedDocuments, AlreadyCredIn24Months, NPDB_Check, Federal_StateOIG, SAM, StateLicenseVerification, DEA_Registration,       
   BoardCertificationVerification, EducationVerification, MedicareOptOutQuery, InitialRequestDate, FollowUp1, FollowUp2, FollowUp3, CommitteeSubmitDate,       
   CommitteeDecisionDate, Comments, USERID from dbo.ProviderInformation where Is_Active=1 AND USERID=@UserId AND ApplicationStatus NOT IN ('Submitted for Credentialing', 'Credentialing Approved', 'Credentialing Rejected', 'Provider is not Responding')  
   and CONVERT(DATE, ProviderApplicationSubmitDate, 110) between CONVERT(DATE, @DateFrom, 110) AND CONVERT(DATE, @DateTo, 110);  
    END  
End
GO

ALTER PROC [dbo].[uspGetAssignAgent]
(
	@PROVIDERNPI VARCHAR(10)
)
AS
BEGIN
	SELECT l.USERID FROM LOGINUSERS L inner join Agent_Master a on l.Agent_ID = a.Agent_ID where a.UserType = 'UserAgent' 
	Except
	SELECT DISTINCT USERID FROM ProviderInformation WHERE ProviderNPI = @PROVIDERNPI 
END
GO

ALTER PROC [dbo].[uspGetAuditorChart]        
(        
 @UserId varchar(50) = null,      
 @FROMDATE varchar(50),      
 @TODATE varchar(50)      
)        
AS        
BEGIN        
    
 IF(@UserId <> '')    
 BEGIN    
  SELECT         
   (select COUNT(IsCompleted) from Provider_Auditinfo Where Audit_UserID=@UserId and IsCompleted = 1 and Is_Active = 1 and AuditAssignedDate between PARSE(@FROMDATE AS datetime USING 'en-US') and  PARSE(@TODATE AS datetime USING 'en-US')) as Completed,   
   (select COUNT(IsCompleted) from Provider_Auditinfo Where Audit_UserID=@UserId and IsCompleted = 0 and Is_Active = 1 and AuditAssignedDate between PARSE(@FROMDATE AS datetime USING 'en-US') and  PARSE(@TODATE AS datetime USING 'en-US')) as Pending      
  
 END    
 ELSE    
 BEGIN    
  SELECT         
   (select COUNT(IsCompleted) from Provider_Auditinfo Where IsCompleted = 1 and Is_Active = 1 and AuditAssignedDate between PARSE(@FROMDATE AS datetime USING 'en-US') and  PARSE(@TODATE AS datetime USING 'en-US')) as Completed,        
   (select COUNT(IsCompleted) from Provider_Auditinfo Where IsCompleted = 0 and Is_Active = 1 and AuditAssignedDate between PARSE(@FROMDATE AS datetime USING 'en-US') and  PARSE(@TODATE AS datetime USING 'en-US')) as Pending    
 END    
END 
GO

ALTER proc [dbo].[uspGetFollowupEmails]        
(        
 @Followup int        
)        
AS        
BEGIN        
 if(@Followup=1)        
 begin        
  select ProviderName, ProviderType,ProviderNPI, ProviderContact, ProviderEmailID, ProviderApplicationSubmitDate,RequestType, ApplicationStatus,     
  StateApplicationForm, SubmittedDocuments, AlreadyCredIn24Months, NPDB_Check, Federal_StateOIG, SAM, StateLicenseVerification, DEA_Registration,     
  BoardCertificationVerification, EducationVerification, MedicareOptOutQuery, InitialRequestDate, FollowUp1, FollowUp2, FollowUp3, CommitteeSubmitDate,     
  CommitteeDecisionDate from dbo.ProviderInformation where Is_Active=1 and (dbo.CountWeekDays(CONVERT(DATE, InitialRequestDate, 103),getdate())>=7 and InitialRequestDate <> '') and FollowUp1 = ''        
 end        
 if(@Followup=2)        
 begin        
  select ProviderName, ProviderType,ProviderNPI, ProviderContact, ProviderEmailID, ProviderApplicationSubmitDate,RequestType, ApplicationStatus,     
  StateApplicationForm, SubmittedDocuments, AlreadyCredIn24Months, NPDB_Check, Federal_StateOIG, SAM, StateLicenseVerification, DEA_Registration,     
  BoardCertificationVerification, EducationVerification, MedicareOptOutQuery, InitialRequestDate, FollowUp1, FollowUp2, FollowUp3, CommitteeSubmitDate,     
  CommitteeDecisionDate from dbo.ProviderInformation where Is_Active=1 and (dbo.CountWeekDays(CONVERT(DATE, FollowUp1, 103),getdate())>=5 and FollowUp1 <> '') and FollowUp2 = ''        
 end        
 if(@Followup=3)        
 begin        
  select ProviderName, ProviderType,ProviderNPI, ProviderContact, ProviderEmailID, ProviderApplicationSubmitDate,RequestType, ApplicationStatus,     
  StateApplicationForm, SubmittedDocuments, AlreadyCredIn24Months, NPDB_Check, Federal_StateOIG, SAM, StateLicenseVerification, DEA_Registration,     
  BoardCertificationVerification, EducationVerification, MedicareOptOutQuery, InitialRequestDate, FollowUp1, FollowUp2, FollowUp3, CommitteeSubmitDate,     
  CommitteeDecisionDate from dbo.ProviderInformation where Is_Active=1 and (dbo.CountWeekDays(CONVERT(DATE, FollowUp2, 103),getdate())>=3 and FollowUp2 <> '') and FollowUp3 = ''        
 end        
END

exec uspGetFollowupEmails 1
GO

ALTER PROC [dbo].[uspGetPendingCompletedData]      
(      
 @UserId varchar(50) = ''      
)      
AS      
BEGIN      
 IF(@UserId = '')      
  BEGIN
  -- FOR ADMIN
   Select p.ProviderName, p.ProviderType, p.ProviderNPI, p.ProviderContact, p.ProviderEmailID, p.ProviderApplicationSubmitDate, p.ApplicationStatus, p.UserID as [AgentUser],       
   a.Audit_UserID as [AuditorId], CASE WHEN a.IsCompleted = 0 THEN 'Pending' ELSE 'Audited' END as [Status], a.AuditAssignedBy as AssignedBy, CAST(a.AuditAssignedDate as varchar(50)) as [AssignedDate],      
   ISNULL(CAST(a.AuditCompletedDate as varchar(50)),'') as CompletedDate from dbo.ProviderInformation p       
   inner join  Provider_Auditinfo a on p.ProviderNPI = a.AuditNPI WHERE p.ApplicationStatus not in ('In Waiting Queue', 'Work In Progress', 'Credentialing Approved', 'Credentialing Rejected') and p.Is_Active = 1        
   order by CAST(p.ProviderApplicationSubmitDate AS DATE) ASC        
  END      
 ELSE      
  BEGIN  
  -- FOR QA
   Select p.ProviderName, p.ProviderType, p.ProviderNPI, p.ProviderContact, p.ProviderEmailID, p.ProviderApplicationSubmitDate, p.ApplicationStatus, p.UserID as [User],
   a.AuditAssignedBy as AssignedBy, CAST(a.AuditAssignedDate as varchar(50)) as [AssignedDate], ISNULL(CAST(a.AuditCompletedDate as varchar(50)),'') as CompletedDate 
   from dbo.ProviderInformation p inner join  Provider_Auditinfo a on p.ProviderNPI = a.AuditNPI   
   WHERE p.ApplicationStatus not in ('In Waiting Queue', 'Work In Progress', 'Credentialing Approved', 'Credentialing Rejected')   
   and p.Is_Active = 1 and a.IsCompleted = 1 and a.Audit_UserID = @UserId order by CAST(p.ProviderApplicationSubmitDate AS DATE) ASC   
  END      
END
GO

ALTER proc [dbo].[uspGetProviderApplicationStatusCount]  
(  
 @UserId varchar(20) = ''  
)  
AS  
Begin  
  
 IF(@UserId = '')  
 BEGIN  
  Select   
  (Select count(ProviderNPI) from dbo.ProviderInformation where Is_Active=1 and ApplicationStatus='In Waiting Queue') as [In Waiting Queue]  
  ,(Select count(ProviderNPI) from dbo.ProviderInformation where Is_Active=1 and ApplicationStatus='Work In Progress') as [Work In Progress]  
  ,(Select count(ProviderNPI) from dbo.ProviderInformation where Is_Active=1 and ApplicationStatus='Missing Information / Documents') as [Missing Information / Documents]  
  ,(Select count(ProviderNPI) from dbo.ProviderInformation where Is_Active=1 and ApplicationStatus='Submitted for Credentialing') as [Submitted for Credentialing]  
  ,(Select count(ProviderNPI) from dbo.ProviderInformation where Is_Active=1 and ApplicationStatus='Provider Not Responding') as [Provider Not Responding]  
  ,(Select count(ProviderNPI) from dbo.ProviderInformation where Is_Active=1 and ApplicationStatus='PSV Red Flag') as [PSV Red Flag]  
  ,(Select count(ProviderNPI) from dbo.ProviderInformation where Is_Active=1 and ApplicationStatus='Credentialing Approved') as [Credentialing Approved]  
  ,(Select count(ProviderNPI) from dbo.ProviderInformation where Is_Active=1 and ApplicationStatus='Credentialing Rejected') as [Credentialing Rejected]  
  ,(Select count(ProviderNPI) from dbo.ProviderInformation where Is_Active=1 and ApplicationStatus='Provider already credentialled') as [Provider already credentialled] 
 END  
 ELSE  
 BEGIN  
  Select   
  (Select count(ProviderNPI) from dbo.ProviderInformation where Is_Active=1 and ApplicationStatus='In Waiting Queue' and USERID=@UserId AND ApplicationStatus NOT IN ('Submitted for Credentialing', 'Credentialing Approved', 'Credentialing Rejected', 'Provi
der is not Responding')) as [In Waiting Queue]  
  ,(Select count(ProviderNPI) from dbo.ProviderInformation where Is_Active=1 and ApplicationStatus='Work In Progress' and USERID=@UserId AND ApplicationStatus NOT IN ('Submitted for Credentialing', 'Credentialing Approved', 'Credentialing Rejected', 'Prov
ider is not Responding')) as [Work In Progress]  
  ,(Select count(ProviderNPI) from dbo.ProviderInformation where Is_Active=1 and ApplicationStatus='Missing Information / Documents' and USERID=@UserId AND ApplicationStatus NOT IN ('Submitted for Credentialing', 'Credentialing Approved', 'Credentialing Rejected', 'P
rovider is not Responding')) as [Missing Information / Documents]  
  ,(Select count(ProviderNPI) from dbo.ProviderInformation where Is_Active=1 and ApplicationStatus='Provider already credentialled' and USERID=@UserId AND ApplicationStatus NOT IN ('Submitted for Credentialing', 'Credentialing Approved', 'Credentialing Rejected', 'Prov
ider is not Responding')) as [Provider already credentialled]  
  ,(Select count(ProviderNPI) from dbo.ProviderInformation where Is_Active=1 and ApplicationStatus='PSV Red Flag' and USERID=@UserId AND ApplicationStatus NOT IN ('Submitted for Credentialing', 'Credentialing Approved', 'Credentialing Rejected', 'Provider
 is not Responding')) as [PSV Red Flag]  
  
 END  
End  
  
  
GO

ALTER proc [dbo].[uspGetProviderApplicationStatusReport]
(
	@ApplicationStatus Varchar(100),
	@UserId varchar(20) = ''
)
AS
Begin
	IF(@UserId = '')
	BEGIN
		Select ProviderName,ProviderType,ProviderNPI,ProviderContact,ProviderEmailID,ProviderApplicationSubmitDate,RequestType, USERID from dbo.ProviderInformation 
		where Is_Active=1 and ApplicationStatus=@ApplicationStatus
	END
	ELSE
	BEGIN
		Select ProviderName,ProviderType,ProviderNPI,ProviderContact,ProviderEmailID,ProviderApplicationSubmitDate,RequestType, USERID from dbo.ProviderInformation 
		where Is_Active=1 and ApplicationStatus=@ApplicationStatus AND USERID=@UserId AND ApplicationStatus NOT IN ('Submitted for Credentialing', 'Credentialing Approved', 'Credentialing Rejected', 'Provider is not Responding')
	END
End
GO

ALTER PROC [dbo].[uspGetProviderData]        
(        
 @ProviderNPI Varchar(30)='',        
 @RecordType int,        
 @UserId varchar(20) = ''        
)        
AS        
Begin        
        
 If(@RecordType=1 and @UserId = '') --Get all records        
 Begin        
  Select dbo.GetTATStatus(ProviderApplicationSubmitDate) as Status, ProviderName, ProviderType, ProviderNPI, ProviderContact, ProviderEmailID, ProviderApplicationSubmitDate, ApplicationStatus, UserID as [User], AllocationDate,         
  RequestType, StateApplicationForm, SubmittedDocuments, AlreadyCredIn24Months, NPDB_Check, Federal_StateOIG, SAM, StateLicenseVerification,         
  DEA_Registration, BoardCertificationVerification, EducationVerification, MedicareOptOutQuery, InitialRequestDate, FollowUp1, FollowUp2, FollowUp3, CommitteeSubmitDate,         
  CommitteeDecisionDate, Comments  from dbo.ProviderInformation order by CAST(ProviderApplicationSubmitDate AS DATE) ASC        
        
 End        
 ELSE If(@RecordType=1 and @UserId != '') --Get Agent records        
 Begin        
  Select dbo.GetTATStatus(ProviderApplicationSubmitDate) as Status, ProviderName, ProviderType, ProviderNPI, ProviderContact, ProviderEmailID, ProviderApplicationSubmitDate, ApplicationStatus, UserID as [User], AllocationDate,         
  RequestType, StateApplicationForm, SubmittedDocuments, AlreadyCredIn24Months, NPDB_Check, Federal_StateOIG, SAM, StateLicenseVerification,         
  DEA_Registration, BoardCertificationVerification, EducationVerification, MedicareOptOutQuery, InitialRequestDate, FollowUp1, FollowUp2, FollowUp3, CommitteeSubmitDate,         
  CommitteeDecisionDate, Comments from dbo.ProviderInformation         
  where 1=1 and Is_Active=1 and USERID=@UserId AND ApplicationStatus NOT IN ('Submitted for Credentialing', 'Credentialing Approved', 'Credentialing Rejected', 'Provider already credentialled', 'Provider Not Responding')         
  order by CAST(ProviderApplicationSubmitDate AS DATE) ASC        
 End        
 Else        
 Begin --Get specific record based on NPI        
          
  Select ProviderName, ProviderType,ProviderNPI, ProviderContact, ProviderEmailID, ProviderApplicationSubmitDate, AllocationDate, RequestType, ApplicationStatus,         
  StateApplicationForm, SubmittedDocuments, AlreadyCredIn24Months, NPDB_Check, Federal_StateOIG, SAM, StateLicenseVerification, DEA_Registration,         
  BoardCertificationVerification, EducationVerification, MedicareOptOutQuery, InitialRequestDate, FollowUp1, FollowUp2, FollowUp3, CommitteeSubmitDate,         
  CommitteeDecisionDate, Comments  from dbo.ProviderInformation where ProviderNPI=@ProviderNPI and Is_Active=1 order by CAST(ProviderApplicationSubmitDate AS DATE) desc        
 End        
         
End 
GO

ALTER PROC [dbo].[uspGetProviderMissingInfoCount]       
(      
  @UserId varchar(20) = '',    
  @FromDate varchar(10) = '',    
  @ToDate varchar(10) = ''    
)      
AS        
Begin        
 IF(@UserId = '' AND @FromDate = '' AND @ToDate = '')     
 BEGIN     
  SELECT    
  (SELECT count(ProviderNPI)    
   FROM dbo.ProviderInformation    
   WHERE Is_Active=1    
     AND FollowUp1 <> '') AS [FollowUp 1],    
    
  (SELECT count(ProviderNPI)    
   FROM dbo.ProviderInformation    
   WHERE Is_Active=1    
     AND FollowUp2 <> '') AS [FollowUp 2],    
    
  (SELECT count(ProviderNPI)    
   FROM dbo.ProviderInformation    
   WHERE Is_Active=1    
     AND FollowUp3 <>'') AS [FollowUp 3]   
 END   
 ELSE   
 BEGIN   
  Select    
  (SELECT count(ProviderNPI)    
   FROM dbo.ProviderInformation    
   WHERE Is_Active=1    
     AND FollowUp1 <> ''    
     AND USERID=@UserId    
     AND ApplicationStatus NOT IN ('Submitted for Credentialing', 'Credentialing Approved', 'Credentialing Rejected', 'Provider is not Responding')    
     AND CAST(ProviderApplicationSubmitDate AS Date) BETWEEN CONVERT(DATE, @FROMDATE, 110) AND CONVERT(DATE, @TODATE, 110)) AS [FollowUp 1],    
    
  (SELECT count(ProviderNPI)    
   FROM dbo.ProviderInformation    
   WHERE Is_Active=1    
     AND FollowUp2 <> ''    
     AND USERID=@UserId    
     AND ApplicationStatus NOT IN ('Submitted for Credentialing',    
                                   'Credentialing Approved',    
                                   'Credentialing Rejected',    
                                   'Provider is not Responding')    
     AND CAST(ProviderApplicationSubmitDate AS Date) BETWEEN CONVERT(DATE, @FROMDATE, 110) AND CONVERT(DATE, @TODATE, 110)) AS [FollowUp 2],    
    
  (SELECT count(ProviderNPI)    
   FROM dbo.ProviderInformation    
   WHERE Is_Active=1    
     AND FollowUp3 <>''    
     AND USERID=@UserId    
     AND ApplicationStatus NOT IN ('Submitted for Credentialing',    
                                   'Credentialing Approved',    
                                   'Credentialing Rejected',    
                                   'Provider is not Responding')    
     AND CAST(ProviderApplicationSubmitDate AS Date) BETWEEN CONVERT(DATE, @FROMDATE, 110) AND CONVERT(DATE, @TODATE, 110)) AS [FollowUp 3]    
      
 END    
END
GO

ALTER proc [dbo].[uspGetProviderMissingInfoReport]  
(  
@Status Varchar(100) ,
@UserId varchar(20) = ''
)  
AS  
Begin  
  IF(@UserId = '')
  BEGIN
	  IF(@Status ='FollowUp1')  
	  BEGIN  
		 Select ProviderName, ProviderNPI, ProviderApplicationSubmitDate, StateApplicationForm, SubmittedDocuments, AlreadyCredIn24Months, NPDB_Check, Federal_StateOIG, SAM, 
		 StateLicenseVerification, DEA_Registration, BoardCertificationVerification,EducationVerification, MedicareOptOutQuery,InitialRequestDate,FollowUp1,FollowUp2,FollowUp3,
		 CommitteeSubmitDate,CommitteeDecisionDate,Comments, USERID from dbo.ProviderInformation where Is_Active=1 and FollowUp1 <> ''  
	  END  
	  IF(@Status ='FollowUp2')  
	  BEGIN  
		 Select ProviderName, ProviderNPI, ProviderApplicationSubmitDate, StateApplicationForm, SubmittedDocuments, AlreadyCredIn24Months, NPDB_Check, Federal_StateOIG, SAM, 
		 StateLicenseVerification, DEA_Registration, BoardCertificationVerification,EducationVerification, MedicareOptOutQuery,InitialRequestDate,FollowUp1,FollowUp2,FollowUp3,
		 CommitteeSubmitDate,CommitteeDecisionDate,Comments, USERID from dbo.ProviderInformation where Is_Active=1 and FollowUp2 <> ''  
	  END  
	  IF(@Status ='FollowUp3')  
	  BEGIN  
		 Select ProviderName, ProviderNPI, ProviderApplicationSubmitDate, StateApplicationForm, SubmittedDocuments, AlreadyCredIn24Months, NPDB_Check, Federal_StateOIG, SAM, 
		 StateLicenseVerification, DEA_Registration, BoardCertificationVerification,EducationVerification, MedicareOptOutQuery,InitialRequestDate,FollowUp1,FollowUp2,FollowUp3,
		 CommitteeSubmitDate,CommitteeDecisionDate,Comments, USERID  from dbo.ProviderInformation where Is_Active=1 and FollowUp3 <> ''  
	  END  
  END
  ELSE
	BEGIN
	IF(@Status ='FollowUp1')  
	  BEGIN  
		 Select ProviderName, ProviderNPI, ProviderApplicationSubmitDate, StateApplicationForm, SubmittedDocuments, AlreadyCredIn24Months, NPDB_Check, Federal_StateOIG, SAM, 
		 StateLicenseVerification, DEA_Registration, BoardCertificationVerification,EducationVerification, MedicareOptOutQuery,InitialRequestDate,FollowUp1,FollowUp2,FollowUp3,
		 CommitteeSubmitDate,CommitteeDecisionDate,Comments, USERID from dbo.ProviderInformation where Is_Active=1 and FollowUp1 <> '' AND USERID=@UserId AND ApplicationStatus NOT IN ('Submitted for Credentialing', 'Credentialing Approved', 'Credentialing Rejected', 'Provider is not Responding') 
	  END  
	  IF(@Status ='FollowUp2')  
	  BEGIN  
		 Select ProviderName, ProviderNPI, ProviderApplicationSubmitDate, StateApplicationForm, SubmittedDocuments, AlreadyCredIn24Months, NPDB_Check, Federal_StateOIG, SAM, 
		 StateLicenseVerification, DEA_Registration, BoardCertificationVerification,EducationVerification, MedicareOptOutQuery,InitialRequestDate,FollowUp1,FollowUp2,FollowUp3,
		 CommitteeSubmitDate,CommitteeDecisionDate,Comments, USERID from dbo.ProviderInformation where Is_Active=1 and FollowUp2 <> '' AND USERID=@UserId AND ApplicationStatus NOT IN ('Submitted for Credentialing', 'Credentialing Approved', 'Credentialing Rejected', 'Provider is not Responding')  
	  END  
	  IF(@Status ='FollowUp3')  
	  BEGIN  
		 Select ProviderName, ProviderNPI, ProviderApplicationSubmitDate, StateApplicationForm, SubmittedDocuments, AlreadyCredIn24Months, NPDB_Check, Federal_StateOIG, SAM, 
		 StateLicenseVerification, DEA_Registration, BoardCertificationVerification,EducationVerification, MedicareOptOutQuery,InitialRequestDate,FollowUp1,FollowUp2,FollowUp3,
		 CommitteeSubmitDate,CommitteeDecisionDate,Comments, USERID from dbo.ProviderInformation where Is_Active=1 and FollowUp3 <> '' AND USERID=@UserId AND ApplicationStatus NOT IN ('Submitted for Credentialing', 'Credentialing Approved', 'Credentialing Rejected', 'Provider is not Responding')  
	  END
	END
End  
GO

ALTER proc [dbo].[uspGetProviderPSV_CheckStatusReport]  
(   
  @Status Varchar(100),  
  @Value Varchar(100),
  @UserId varchar(20) = ''
)  
AS  
Begin  
  
	Declare @query varchar(max)=''  
	IF(@UserId = '')
	BEGIN
		set @query='Select
		ProviderName,
		ProviderNPI,
		ProviderApplicationSubmitDate,
		StateApplicationForm,  
		SubmittedDocuments,  
		AlreadyCredIn24Months,   
		NPDB_Check,  
		Federal_StateOIG,  
		SAM,  
		StateLicenseVerification,  
		DEA_Registration,  
		BoardCertificationVerification,  
		EducationVerification,  
		MedicareOptOutQuery,
		USERID
		from dbo.ProviderInformation   
		where Is_Active=1 and ' + @Status + '=''' + @Value + ''''  
    END
	ELSE
	BEGIN
		set @query='Select
		ProviderName,
		ProviderNPI,
		ProviderApplicationSubmitDate,
		StateApplicationForm,  
		SubmittedDocuments,  
		AlreadyCredIn24Months,   
		NPDB_Check,  
		Federal_StateOIG,  
		SAM,  
		StateLicenseVerification,  
		DEA_Registration,  
		BoardCertificationVerification,  
		EducationVerification,  
		MedicareOptOutQuery,
		USERID
		from dbo.ProviderInformation   
		where Is_Active=1 and ' + @Status + '=''' + @Value + ''' AND USERID='''+ @UserId +''' AND ApplicationStatus NOT IN (''Submitted for Credentialing'', ''Credentialing Approved'', ''Credentialing Rejected'', ''Provider is not Responding'')'
	END
	EXEC (@query)  
   
End
GO

ALTER PROC [dbo].[uspGetProviderTypes]  
AS  
BEGIN  
 SELECT ProviderMasterDataID AS ID, ProviderMasterDataDescription AS PROVIDERTYPES  
  FROM ProviderMasterDataInfo   
   WHERE ProviderMasterTypeID=1   
    ORDER BY ProviderMasterDataDescription ASC  
END
GO

ALTER proc [dbo].[uspGetPSV_CheckCount]
(
	@UserId varchar(20) = ''
)
AS
Begin
	IF(@UserId = '')
	BEGIN
		Select 
		(Select count(ProviderNPI) from dbo.ProviderInformation where Is_Active=1 and StateApplicationForm='Pending') as StateApplicationFormPending
		,(Select count(ProviderNPI) from dbo.ProviderInformation where Is_Active=1 and StateApplicationForm='Verified') as StateApplicationFormVerified
		,(Select count(ProviderNPI) from dbo.ProviderInformation where Is_Active=1 and StateApplicationForm='Followup with Provider') as StateApplicationFormFollowup
		,(Select count(ProviderNPI) from dbo.ProviderInformation where Is_Active=1 and StateApplicationForm='Not Applicable') as StateApplicationFormNotApplicable
		,(Select count(ProviderNPI) from dbo.ProviderInformation where Is_Active=1 and StateApplicationForm='On hold') as StateApplicationFormOnHold
		,(Select count(ProviderNPI) from dbo.ProviderInformation where Is_Active=1 and SubmittedDocuments='Pending') as SubmittedDocumentsPending
		,(Select count(ProviderNPI) from dbo.ProviderInformation where Is_Active=1 and SubmittedDocuments='Verified') as SubmittedDocumentsVerified
		,(Select count(ProviderNPI) from dbo.ProviderInformation where Is_Active=1 and SubmittedDocuments='Followup with Provider') as SubmittedDocumentsFollowup
		,(Select count(ProviderNPI) from dbo.ProviderInformation where Is_Active=1 and SubmittedDocuments='Not Applicable') as SubmittedDocumentsNotApplicable
		,(Select count(ProviderNPI) from dbo.ProviderInformation where Is_Active=1 and SubmittedDocuments='On hold') as SubmittedDocumentsOnHold
		,(Select count(ProviderNPI) from dbo.ProviderInformation where Is_Active=1 and NPDB_Check='Pending') as NPDB_CheckPending
		,(Select count(ProviderNPI) from dbo.ProviderInformation where Is_Active=1 and NPDB_Check='Verified') as NPDB_CheckVerified
		--,(Select count(ProviderNPI) from dbo.ProviderInformation where Is_Active=1 and NPDB_Check='Followup with Provider') as NPDB_CheckFollowup
		,(Select count(ProviderNPI) from dbo.ProviderInformation where Is_Active=1 and NPDB_Check='Red Flag') as NPDB_CheckRedFlag
		,(Select count(ProviderNPI) from dbo.ProviderInformation where Is_Active=1 and NPDB_Check='Not Applicable') as NPDB_CheckNotApplicable
		,(Select count(ProviderNPI) from dbo.ProviderInformation where Is_Active=1 and NPDB_Check='On hold') as NPDB_CheckOnHold
		,(Select count(ProviderNPI) from dbo.ProviderInformation where Is_Active=1 and Federal_StateOIG='Verified') as Federal_StateOIGVerified
		--,(Select count(ProviderNPI) from dbo.ProviderInformation where Is_Active=1 and Federal_StateOIG='Followup with Provider') as Federal_StateOIGFollowup
		,(Select count(ProviderNPI) from dbo.ProviderInformation where Is_Active=1 and Federal_StateOIG='Pending') as Federal_StateOIGPending
		,(Select count(ProviderNPI) from dbo.ProviderInformation where Is_Active=1 and Federal_StateOIG='Red Flag') as Federal_StateOIGRedFlag
		,(Select count(ProviderNPI) from dbo.ProviderInformation where Is_Active=1 and  Federal_StateOIG='Not Applicable') as  Federal_StateOIGNotApplicable
		,(Select count(ProviderNPI) from dbo.ProviderInformation where Is_Active=1 and  Federal_StateOIG='On hold') as  Federal_StateOIGOnHold
		,(Select count(ProviderNPI) from dbo.ProviderInformation where Is_Active=1 and SAM='Followup with Provider') as SAMFollowup
		,(Select count(ProviderNPI) from dbo.ProviderInformation where Is_Active=1 and SAM='Pending') as SAMPending
		,(Select count(ProviderNPI) from dbo.ProviderInformation where Is_Active=1 and SAM='Verified') as SAMVerified
		,(Select count(ProviderNPI) from dbo.ProviderInformation where Is_Active=1 and SAM='Red Flag') as SAMRedFlag
		,(Select count(ProviderNPI) from dbo.ProviderInformation where Is_Active=1 and  SAM='Not Applicable') as  SAMNotApplicable
		,(Select count(ProviderNPI) from dbo.ProviderInformation where Is_Active=1 and  SAM='On hold') as  SAMOnHold
	END
	ELSE
	BEGIN
		Select 
		(Select count(ProviderNPI) from dbo.ProviderInformation where Is_Active=1 and StateApplicationForm='Pending' and USERID=@UserId AND ApplicationStatus NOT IN ('Submitted for Credentialing', 'Credentialing Approved', 'Credentialing Rejected', 'Provider is not Responding')) as StateApplicationFormPending
		,(Select count(ProviderNPI) from dbo.ProviderInformation where Is_Active=1 and StateApplicationForm='Verified' and USERID=@UserId AND ApplicationStatus NOT IN ('Submitted for Credentialing', 'Credentialing Approved', 'Credentialing Rejected', 'Provider is not Responding')) as StateApplicationFormVerified
		,(Select count(ProviderNPI) from dbo.ProviderInformation where Is_Active=1 and StateApplicationForm='Followup with Provider' and USERID=@UserId AND ApplicationStatus NOT IN ('Submitted for Credentialing', 'Credentialing Approved', 'Credentialing Rejected', 'Provider is not Responding')) as StateApplicationFormFollowup
		,(Select count(ProviderNPI) from dbo.ProviderInformation where Is_Active=1 and StateApplicationForm='Not Applicable' and USERID=@UserId AND ApplicationStatus NOT IN ('Submitted for Credentialing', 'Credentialing Approved', 'Credentialing Rejected', 'Provider is not Responding')) as StateApplicationFormNotApplicable
		,(Select count(ProviderNPI) from dbo.ProviderInformation where Is_Active=1 and StateApplicationForm='On hold' and USERID=@UserId AND ApplicationStatus NOT IN ('Submitted for Credentialing', 'Credentialing Approved', 'Credentialing Rejected', 'Provider is not Responding')) as StateApplicationFormOnHold
		,(Select count(ProviderNPI) from dbo.ProviderInformation where Is_Active=1 and SubmittedDocuments='Pending' and USERID=@UserId AND ApplicationStatus NOT IN ('Submitted for Credentialing', 'Credentialing Approved', 'Credentialing Rejected', 'Provider is not Responding')) as SubmittedDocumentsPending
		,(Select count(ProviderNPI) from dbo.ProviderInformation where Is_Active=1 and SubmittedDocuments='Verified' and USERID=@UserId AND ApplicationStatus NOT IN ('Submitted for Credentialing', 'Credentialing Approved', 'Credentialing Rejected', 'Provider is not Responding')) as SubmittedDocumentsVerified
		,(Select count(ProviderNPI) from dbo.ProviderInformation where Is_Active=1 and SubmittedDocuments='Followup with Provider' and USERID=@UserId AND ApplicationStatus NOT IN ('Submitted for Credentialing', 'Credentialing Approved', 'Credentialing Rejected', 'Provider is not Responding')) as SubmittedDocumentsFollowup
		,(Select count(ProviderNPI) from dbo.ProviderInformation where Is_Active=1 and SubmittedDocuments='Not Applicable' and USERID=@UserId AND ApplicationStatus NOT IN ('Submitted for Credentialing', 'Credentialing Approved', 'Credentialing Rejected', 'Provider is not Responding')) as SubmittedDocumentsNotApplicable
		,(Select count(ProviderNPI) from dbo.ProviderInformation where Is_Active=1 and SubmittedDocuments='On hold' and USERID=@UserId AND ApplicationStatus NOT IN ('Submitted for Credentialing', 'Credentialing Approved', 'Credentialing Rejected', 'Provider is not Responding')) as SubmittedDocumentsOnHold
		,(Select count(ProviderNPI) from dbo.ProviderInformation where Is_Active=1 and NPDB_Check='Pending' and USERID=@UserId AND ApplicationStatus NOT IN ('Submitted for Credentialing', 'Credentialing Approved', 'Credentialing Rejected', 'Provider is not Responding')) as NPDB_CheckPending
		,(Select count(ProviderNPI) from dbo.ProviderInformation where Is_Active=1 and NPDB_Check='Verified' and USERID=@UserId AND ApplicationStatus NOT IN ('Submitted for Credentialing', 'Credentialing Approved', 'Credentialing Rejected', 'Provider is not Responding')) as NPDB_CheckVerified
		--,(Select count(ProviderNPI) from dbo.ProviderInformation where Is_Active=1 and NPDB_Check='Followup with Provider') as NPDB_CheckFollowup
		,(Select count(ProviderNPI) from dbo.ProviderInformation where Is_Active=1 and NPDB_Check='Red Flag' and USERID=@UserId AND ApplicationStatus NOT IN ('Submitted for Credentialing', 'Credentialing Approved', 'Credentialing Rejected', 'Provider is not Responding')) as NPDB_CheckRedFlag
		,(Select count(ProviderNPI) from dbo.ProviderInformation where Is_Active=1 and NPDB_Check='Not Applicable' and USERID=@UserId AND ApplicationStatus NOT IN ('Submitted for Credentialing', 'Credentialing Approved', 'Credentialing Rejected', 'Provider is not Responding')) as NPDB_CheckNotApplicable
		,(Select count(ProviderNPI) from dbo.ProviderInformation where Is_Active=1 and NPDB_Check='On hold' and USERID=@UserId AND ApplicationStatus NOT IN ('Submitted for Credentialing', 'Credentialing Approved', 'Credentialing Rejected', 'Provider is not Responding')) as NPDB_CheckOnHold
		,(Select count(ProviderNPI) from dbo.ProviderInformation where Is_Active=1 and Federal_StateOIG='Verified' and USERID=@UserId AND ApplicationStatus NOT IN ('Submitted for Credentialing', 'Credentialing Approved', 'Credentialing Rejected', 'Provider is not Responding')) as Federal_StateOIGVerified
		--,(Select count(ProviderNPI) from dbo.ProviderInformation where Is_Active=1 and Federal_StateOIG='Followup with Provider') as Federal_StateOIGFollowup
		,(Select count(ProviderNPI) from dbo.ProviderInformation where Is_Active=1 and Federal_StateOIG='Pending' and USERID=@UserId AND ApplicationStatus NOT IN ('Submitted for Credentialing', 'Credentialing Approved', 'Credentialing Rejected', 'Provider is not Responding')) as Federal_StateOIGPending
		,(Select count(ProviderNPI) from dbo.ProviderInformation where Is_Active=1 and Federal_StateOIG='Red Flag' and USERID=@UserId AND ApplicationStatus NOT IN ('Submitted for Credentialing', 'Credentialing Approved', 'Credentialing Rejected', 'Provider is not Responding')) as Federal_StateOIGRedFlag
		,(Select count(ProviderNPI) from dbo.ProviderInformation where Is_Active=1 and  Federal_StateOIG='Not Applicable' and USERID=@UserId AND ApplicationStatus NOT IN ('Submitted for Credentialing', 'Credentialing Approved', 'Credentialing Rejected', 'Provider is not Responding')) as  Federal_StateOIGNotApplicable
		,(Select count(ProviderNPI) from dbo.ProviderInformation where Is_Active=1 and  Federal_StateOIG='On hold' and USERID=@UserId AND ApplicationStatus NOT IN ('Submitted for Credentialing', 'Credentialing Approved', 'Credentialing Rejected', 'Provider is not Responding')) as  Federal_StateOIGOnHold
		,(Select count(ProviderNPI) from dbo.ProviderInformation where Is_Active=1 and SAM='Followup with Provider' and USERID=@UserId AND ApplicationStatus NOT IN ('Submitted for Credentialing', 'Credentialing Approved', 'Credentialing Rejected', 'Provider is not Responding')) as SAMFollowup
		,(Select count(ProviderNPI) from dbo.ProviderInformation where Is_Active=1 and SAM='Pending' and USERID=@UserId AND ApplicationStatus NOT IN ('Submitted for Credentialing', 'Credentialing Approved', 'Credentialing Rejected', 'Provider is not Responding')) as SAMPending
		,(Select count(ProviderNPI) from dbo.ProviderInformation where Is_Active=1 and SAM='Verified' and USERID=@UserId AND ApplicationStatus NOT IN ('Submitted for Credentialing', 'Credentialing Approved', 'Credentialing Rejected', 'Provider is not Responding')) as SAMVerified
		,(Select count(ProviderNPI) from dbo.ProviderInformation where Is_Active=1 and SAM='Red Flag' and USERID=@UserId AND ApplicationStatus NOT IN ('Submitted for Credentialing', 'Credentialing Approved', 'Credentialing Rejected', 'Provider is not Responding')) as SAMRedFlag
		,(Select count(ProviderNPI) from dbo.ProviderInformation where Is_Active=1 and  SAM='Not Applicable' and USERID=@UserId AND ApplicationStatus NOT IN ('Submitted for Credentialing', 'Credentialing Approved', 'Credentialing Rejected', 'Provider is not Responding')) as  SAMNotApplicable
		,(Select count(ProviderNPI) from dbo.ProviderInformation where Is_Active=1 and  SAM='On hold' and USERID=@UserId AND ApplicationStatus NOT IN ('Submitted for Credentialing', 'Credentialing Approved', 'Credentialing Rejected', 'Provider is not Responding')) as  SAMOnHold
	END
	
End
GO

ALTER proc [dbo].[uspGetPSVCheckCount]
(
	@UserId varchar(20) = ''
)
AS    
Begin    
	IF(@UserId = '')
	BEGIN
		 SELECT 'Submitted Documents' AS ColumnName,  
			 COUNT(CASE WHEN SubmittedDocuments = 'Verified' THEN 1 END) AS Verified,  
			 COUNT(CASE WHEN SubmittedDocuments = 'Pending' THEN 1 END) AS Pending,  
			 COUNT(CASE WHEN SubmittedDocuments = 'Followup with Provider' THEN 1 END) AS [Followup with Provider],  
			 COUNT(CASE WHEN SubmittedDocuments = 'Not Applicable' THEN 1 END) AS [Not Applicable],  
			 COUNT(CASE WHEN SubmittedDocuments = 'On Hold' THEN 1 END) AS [On Hold], 
			 '' AS [Red Flag]
		 FROM ProviderInformation  
  
		 UNION ALL  
  
		 SELECT 'State License Verification',  
			 COUNT(CASE WHEN StateLicenseVerification = 'Verified' THEN 1 END),  
			 COUNT(CASE WHEN StateLicenseVerification = 'Pending' THEN 1 END),  
			 COUNT(CASE WHEN StateLicenseVerification = 'Followup with Provider' THEN 1 END),  
			 COUNT(CASE WHEN StateLicenseVerification = 'Not Applicable' THEN 1 END),  
			 COUNT(CASE WHEN StateLicenseVerification = 'On Hold' THEN 1 END),
			 ''
		 FROM ProviderInformation  
  
		 UNION ALL  
  
		 SELECT 'NPDB_Check',  
			 COUNT(CASE WHEN NPDB_Check = 'Verified' THEN 1 END),  
			 COUNT(CASE WHEN NPDB_Check = 'Pending' THEN 1 END),  
			 COUNT(CASE WHEN NPDB_Check = 'Followup with Provider' THEN 1 END),  
			 COUNT(CASE WHEN NPDB_Check = 'Not Applicable' THEN 1 END),  
			 COUNT(CASE WHEN NPDB_Check = 'On Hold' THEN 1 END), 
			 COUNT(CASE WHEN NPDB_Check = 'Red Flag' THEN 1 END)  
		 FROM ProviderInformation  
  
		 UNION ALL  
  
		 SELECT 'Federal_State OIG',  
			 COUNT(CASE WHEN Federal_StateOIG = 'Verified' THEN 1 END),  
			 COUNT(CASE WHEN Federal_StateOIG = 'Pending' THEN 1 END),  
			 COUNT(CASE WHEN Federal_StateOIG = 'Followup with Provider' THEN 1 END),  
			 COUNT(CASE WHEN Federal_StateOIG = 'Not Applicable' THEN 1 END),  
			 COUNT(CASE WHEN Federal_StateOIG = 'On Hold' THEN 1 END),
			 COUNT(CASE WHEN Federal_StateOIG = 'Red Flag' THEN 1 END)  
		 FROM ProviderInformation  
  
		 UNION ALL  
  
		 SELECT 'SAM',  
			 COUNT(CASE WHEN SAM = 'Verified' THEN 1 END),  
			 COUNT(CASE WHEN SAM = 'Pending' THEN 1 END),  
			 COUNT(CASE WHEN SAM = 'Followup with Provider' THEN 1 END),  
			 COUNT(CASE WHEN SAM = 'Not Applicable' THEN 1 END),  
			 COUNT(CASE WHEN SAM = 'On Hold' THEN 1 END),  
			 COUNT(CASE WHEN SAM = 'Red Flag' THEN 1 END)  
		 FROM ProviderInformation;
	END
	ELSE
	BEGIN
		SELECT 'Submitted Documents' AS ColumnName,  
			 COUNT(CASE WHEN SubmittedDocuments = 'Verified' THEN 1 END) AS Verified,  
			 COUNT(CASE WHEN SubmittedDocuments = 'Pending' THEN 1 END) AS Pending,  
			 COUNT(CASE WHEN SubmittedDocuments = 'Followup with Provider' THEN 1 END) AS [Followup with Provider],  
			 COUNT(CASE WHEN SubmittedDocuments = 'Not Applicable' THEN 1 END) AS [Not Applicable],  
			 COUNT(CASE WHEN SubmittedDocuments = 'On Hold' THEN 1 END) AS [On Hold], 
			 '' AS [Red Flag]
		 FROM ProviderInformation WHERE USERID=@UserId AND ApplicationStatus NOT IN ('Submitted for Credentialing', 'Credentialing Approved', 'Credentialing Rejected', 'Provider is not Responding')  
  
		 UNION ALL  
  
		 SELECT 'State License Verification',  
			 COUNT(CASE WHEN StateLicenseVerification = 'Verified' THEN 1 END),  
			 COUNT(CASE WHEN StateLicenseVerification = 'Pending' THEN 1 END),  
			 COUNT(CASE WHEN StateLicenseVerification = 'Followup with Provider' THEN 1 END),  
			 COUNT(CASE WHEN StateLicenseVerification = 'Not Applicable' THEN 1 END),  
			 COUNT(CASE WHEN StateLicenseVerification = 'On Hold' THEN 1 END),
			 ''
		 FROM ProviderInformation WHERE USERID=@UserId AND ApplicationStatus NOT IN ('Submitted for Credentialing', 'Credentialing Approved', 'Credentialing Rejected', 'Provider is not Responding')  
  
		 UNION ALL  
  
		 SELECT 'NPDB_Check',  
			 COUNT(CASE WHEN NPDB_Check = 'Verified' THEN 1 END),  
			 COUNT(CASE WHEN NPDB_Check = 'Pending' THEN 1 END),  
			 COUNT(CASE WHEN NPDB_Check = 'Followup with Provider' THEN 1 END),  
			 COUNT(CASE WHEN NPDB_Check = 'Not Applicable' THEN 1 END),  
			 COUNT(CASE WHEN NPDB_Check = 'On Hold' THEN 1 END), 
			 COUNT(CASE WHEN NPDB_Check = 'Red Flag' THEN 1 END)  
		 FROM ProviderInformation WHERE USERID=@UserId AND ApplicationStatus NOT IN ('Submitted for Credentialing', 'Credentialing Approved', 'Credentialing Rejected', 'Provider is not Responding')  
  
		 UNION ALL  
  
		 SELECT 'Federal_State OIG',  
			 COUNT(CASE WHEN Federal_StateOIG = 'Verified' THEN 1 END),  
			 COUNT(CASE WHEN Federal_StateOIG = 'Pending' THEN 1 END),  
			 COUNT(CASE WHEN Federal_StateOIG = 'Followup with Provider' THEN 1 END),  
			 COUNT(CASE WHEN Federal_StateOIG = 'Not Applicable' THEN 1 END),  
			 COUNT(CASE WHEN Federal_StateOIG = 'On Hold' THEN 1 END),
			 COUNT(CASE WHEN Federal_StateOIG = 'Red Flag' THEN 1 END)  
		 FROM ProviderInformation WHERE USERID=@UserId AND ApplicationStatus NOT IN ('Submitted for Credentialing', 'Credentialing Approved', 'Credentialing Rejected', 'Provider is not Responding')   
  
		 UNION ALL  
  
		 SELECT 'SAM',  
			 COUNT(CASE WHEN SAM = 'Verified' THEN 1 END),  
			 COUNT(CASE WHEN SAM = 'Pending' THEN 1 END),  
			 COUNT(CASE WHEN SAM = 'Followup with Provider' THEN 1 END),  
			 COUNT(CASE WHEN SAM = 'Not Applicable' THEN 1 END),  
			 COUNT(CASE WHEN SAM = 'On Hold' THEN 1 END),  
			 COUNT(CASE WHEN SAM = 'Red Flag' THEN 1 END)  
		 FROM ProviderInformation WHERE USERID=@UserId AND ApplicationStatus NOT IN ('Submitted for Credentialing', 'Credentialing Approved', 'Credentialing Rejected', 'Provider is not Responding')  
	END
     
End
GO

ALTER PROC [dbo].[uspGetQAAllocationData]          
(
    @UserId VARCHAR(20) = '',  
    @ProviderType VARCHAR(50) = NULL,  
    @ApplicationStatus VARCHAR(50) = NULL,  
    @AgentID VARCHAR(50) = NULL,  
    @SearchText VARCHAR(MAX) = NULL,  
    @FromDate VARCHAR(50) = NULL,  
    @ToDate VARCHAR(MAX) = NULL,  
    @PageNumber INT = 1,  
    @PageSize INT = 10  
)          
AS          
BEGIN          
    SET NOCOUNT ON;  
  
    DECLARE @Offset INT = (@PageNumber - 1) * @PageSize;  
  
    IF (@UserId = '')    
    BEGIN    
        -- For Admin  
        IF (@PageNumber != 0)  
        BEGIN  
            WITH FilteredData AS  
            (
                SELECT   
                    ProviderName,
					ProviderType,
					ProviderNPI,
					ProviderContact,
					ProviderEmailID,
					ProviderApplicationSubmitDate,
					ApplicationStatus,
					UserID AS [User]
                FROM dbo.ProviderInformation
                WHERE 
                    ApplicationStatus NOT IN (
                        'In Waiting Queue', 'Work In Progress', 'Credentialing Approved',
                        'Credentialing Rejected', 'Provider already credentialled', 'Provider Not Responding'
                    )
                    AND Is_Active = 1
                    AND USERID <> ''
                    AND ProviderNPI NOT IN (
                        SELECT AuditNPI FROM Provider_Auditinfo WHERE Is_Active = 1
                    )
                    AND (
                        (@ProviderType IS NULL OR @ProviderType = '' OR ProviderType = @ProviderType)
                        AND (@ApplicationStatus IS NULL OR @ApplicationStatus = '' OR ApplicationStatus = @ApplicationStatus)
                        AND (@AgentID IS NULL OR @AgentID = '' OR USERID = @AgentID)
                        AND (@SearchText IS NULL OR @SearchText = '' OR 
                            ProviderName LIKE '%' + @SearchText + '%' OR  
                            ProviderNPI LIKE '%' + @SearchText + '%' OR  
                            ProviderType LIKE '%' + @SearchText + '%' OR  
                            ApplicationStatus LIKE '%' + @SearchText + '%' OR  
                            ProviderApplicationSubmitDate LIKE '%' + @SearchText + '%' OR  
                            USERID LIKE '%' + @SearchText + '%'
                        )
                        AND (@FromDate IS NULL OR @FromDate = '' OR @ToDate IS NULL OR @ToDate = '' OR   
                            CONVERT(DATE, ProviderApplicationSubmitDate, 110) 
                                BETWEEN CONVERT(DATE, @FromDate, 110) AND CONVERT(DATE, @ToDate, 110)
                        )
                    )
            )
            SELECT   
                *,  
                (SELECT COUNT(*) FROM FilteredData) AS TotalCount  
            FROM FilteredData  
            ORDER BY CAST(ProviderApplicationSubmitDate AS DATE) ASC  
            OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;  
        END  
        ELSE  
        BEGIN  
            SELECT   
                p.ProviderName,
                p.ProviderType,
                p.ProviderNPI,
                p.ProviderContact,
                p.ProviderEmailID,
                p.ProviderApplicationSubmitDate,
                p.ApplicationStatus,
                p.UserID AS [User],
                a.AuditAssignedBy,
                a.AuditAssignedDate
            FROM dbo.ProviderInformation p
            INNER JOIN Provider_Auditinfo a ON p.ProviderNPI = a.AuditNPI
            WHERE 
                ApplicationStatus NOT IN (
                    'In Waiting Queue', 'Work In Progress', 'Credentialing Approved',
                    'Credentialing Rejected', 'Provider already credentialled', 'Provider Not Responding'
                )
                AND p.Is_Active = 1
                AND USERID <> ''
                AND ProviderNPI NOT IN (
                    SELECT AuditNPI FROM Provider_Auditinfo WHERE Is_Active = 1
                );
        END  
    END    
    ELSE    
    BEGIN    
        -- For QA  
        IF (@PageNumber != 0)  
        BEGIN  
            WITH FilteredData AS  
            (
                SELECT   
                    ProviderName,
                    ProviderType,
                    ProviderNPI,
                    ProviderContact,
                    ProviderEmailID,
                    ProviderApplicationSubmitDate,
                    ApplicationStatus,
                    UserID AS [User]
                FROM dbo.ProviderInformation
                WHERE 
                    ApplicationStatus NOT IN (
                        'In Waiting Queue', 'Work In Progress', 'Credentialing Approved',
                        'Credentialing Rejected', 'Provider already credentialled', 'Provider Not Responding'
                    )
                    AND Is_Active = 1
                    AND ProviderNPI IN (
                        SELECT AuditNPI
                        FROM Provider_Auditinfo
                        WHERE AUDIT_USERID = @UserId
                            AND IsCompleted = 0
                            AND Is_Active = 1
                    )
                    AND (
                        (@ProviderType IS NULL OR @ProviderType = '' OR ProviderType = @ProviderType)
                        AND (@ApplicationStatus IS NULL OR @ApplicationStatus = '' OR ApplicationStatus = @ApplicationStatus)
                        AND (@AgentID IS NULL OR @AgentID = '' OR USERID = @AgentID)
                        AND (@SearchText IS NULL OR @SearchText = '' OR  
                            ProviderName LIKE '%' + @SearchText + '%' OR  
                            ProviderNPI LIKE '%' + @SearchText + '%' OR  
                            ProviderType LIKE '%' + @SearchText + '%' OR  
                            ApplicationStatus LIKE '%' + @SearchText + '%' OR  
                            ProviderApplicationSubmitDate LIKE '%' + @SearchText + '%' OR  
                            USERID LIKE '%' + @SearchText + '%'
                        )
                        AND (@FromDate IS NULL OR @FromDate = '' OR @ToDate IS NULL OR @ToDate = '' OR   
                            CONVERT(DATE, ProviderApplicationSubmitDate, 110) 
                                BETWEEN CONVERT(DATE, @FromDate, 110) AND CONVERT(DATE, @ToDate, 110)
                        )
                    )
            )
            SELECT   
                *,  
                (SELECT COUNT(*) FROM FilteredData) AS TotalCount  
            FROM FilteredData  
            ORDER BY CAST(ProviderApplicationSubmitDate AS DATE) ASC  
            OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;  
        END  
        ELSE  
        BEGIN  
            SELECT   
                p.ProviderName,
                p.ProviderType,
                p.ProviderNPI,
                p.ProviderContact,
                p.ProviderEmailID,
                p.ProviderApplicationSubmitDate,
                p.ApplicationStatus,
                p.UserID AS [User],
                a.AuditAssignedBy,
                a.AuditAssignedDate
            FROM dbo.ProviderInformation p
            INNER JOIN Provider_Auditinfo a ON p.ProviderNPI = a.AuditNPI
            WHERE 
                ApplicationStatus NOT IN (
                    'In Waiting Queue', 'Work In Progress', 'Credentialing Approved',
                    'Credentialing Rejected', 'Provider already credentialled', 'Provider Not Responding'
                )
                AND p.Is_Active = 1
                AND ProviderNPI IN (
                    SELECT AuditNPI
                    FROM Provider_Auditinfo
                    WHERE AUDIT_USERID = @UserId
                        AND IsCompleted = 0
                        AND Is_Active = 1
                );
        END  
    END        
END
GO

ALTER PROC [dbo].[uspGetQAUser]  
(  
 @UserType varchar(50)  
)  
AS        
BEGIN        
  SELECT L.ID, L.UserId FROM LoginUsers L     
   INNER JOIN UserRoles U     
    ON L.ID = U.UserID     
   INNER JOIN ROLES R     
    ON U.RoleID = R.RoleID     
  WHERE R.RoleName =@UserType AND L.Active = 1
	ORDER BY L.UserId ASC
END
GO

ALTER PROC [dbo].[uspGetTATStatusChartData]    
(    
    @UserId varchar(20),    
    @FROMDATE varchar(10),    
    @TODATE varchar(10)    
)    
AS    
BEGIN    
    DECLARE @UserType varchar(50);    
    
    SELECT @UserType = UserType    
    FROM Agent_Master    
    WHERE Agent_ID = (SELECT Agent_ID FROM LoginUsers WHERE UserId = @UserId);    
    
    IF(@UserType = 'Supervisor')    
    BEGIN    
    SELECT   
   dbo.GetTATStatus(ProviderApplicationSubmitDate) as Status,   
   Count(*) as Count    
    FROM   
   dbo.ProviderInformation  
    WHERE   
   CAST(ProviderApplicationSubmitDate AS DATE) BETWEEN CONVERT(DATE, @FROMDATE, 110) AND CONVERT(DATE, @TODATE, 110)  
    GROUP BY   
   dbo.GetTATStatus(ProviderApplicationSubmitDate)  
    ORDER BY   
   CASE dbo.GetTATStatus(ProviderApplicationSubmitDate)  
    WHEN 'Past Due' THEN 1  
    WHEN 'Due in 0-5 Days' THEN 2  
    WHEN 'Due in 6-10 Days' THEN 3  
    WHEN 'Due in 11-15 Days' THEN 4  
    ELSE 5  
   END  
 END   
 ELSE  
 BEGIN  
  SELECT   
   dbo.GetTATStatus(ProviderApplicationSubmitDate) as Status,   
   Count(*) as Count    
     FROM   
   dbo.ProviderInformation  
     WHERE   
   CAST(ProviderApplicationSubmitDate AS DATE) BETWEEN CONVERT(DATE, @FROMDATE, 110) AND CONVERT(DATE, @TODATE, 110)  
   AND (USERID = @UserId)  
  GROUP BY   
   dbo.GetTATStatus(ProviderApplicationSubmitDate)  
  ORDER BY   
   CASE dbo.GetTATStatus(ProviderApplicationSubmitDate)  
    WHEN 'Past Due' THEN 1  
    WHEN 'Due in 0-5 Days' THEN 2  
    WHEN 'Due in 6-10 Days' THEN 3  
    WHEN 'Due in 11-15 Days' THEN 4  
    ELSE 5  
   END  
 END  
END  
GO

 ALTER PROC [dbo].[uspGetTriggerEmailData] 
 (
	@USERID VARCHAR(50)
 )
 AS  
 BEGIN  
	 SELECT   
	  dbo.GetTATStatus(CAST(ProviderApplicationSubmitDate AS DATE)) AS [Status],  
	  ProviderName,   
	  ProviderNPI,  
	  ProviderType,   
	  ProviderContact,   
	  ProviderEmailID,   
	  ApplicationStatus,   
	  ProviderApplicationSubmitDate,   
	  AllocationDate       
	 FROM dbo.ProviderInformation WHERE USERID = @USERID
	 ORDER BY CAST(ProviderApplicationSubmitDate AS DATE) ASC;  
 END  

   
    
    
    
GO

ALTER PROC [dbo].[uspGetUpdateLastTriggerEmail]   
 (  
  @Type int 
 )  
 AS    
 BEGIN    
 DECLARE @LastTrigger datetime, @Diffhour int
 IF(@Type =  1)  
  BEGIN  
   SELECT @LastTrigger = LastTrigger FROM TriggerEmailInfo;    
  
   SELECT @Diffhour = DATEDIFF(HOUR,@LastTrigger,GETDATE())  
  
   SELECT (CASE WHEN @Diffhour < 24 THEN 0 ELSE 1 END) AS IsValid  
  END  
 ELSE  
  BEGIN  
   Select @LastTrigger = LastTrigger FROM TriggerEmailInfo
   IF(@LastTrigger is NULL)
    BEGIN
      INSERT TriggerEmailInfo VALUES (GETDATE())
    END
   ELSE
    BEGIN
	 UPDATE TriggerEmailInfo SET LastTrigger = GETDATE()
	END
   SELECT 1
  END  
END 
GO

ALTER PROC [dbo].[uspGetUserRoles]
(
  @UserID varchar(20)
)
AS
BEGIN
  Select * from Roles where RoleId in (Select RoleID from UserRoles where UserID = (Select ID from LoginUsers where UserId = @UserID))
END
GO

ALTER PROC [dbo].[uspInsertUserRole]
(
    @UserName VARCHAR(100),
    @RoleName VARCHAR(50)
)
AS
BEGIN
    DECLARE @RoleID INT, @UserID INT

    SELECT @RoleID = RoleID FROM Roles WHERE RoleName = @RoleName;
	SELECT @UserID = ID FROM LoginUsers WHERE UserId = @UserName;

    IF @RoleID IS NOT NULL
    BEGIN
        INSERT INTO UserRoles (UserID, RoleID)
        VALUES (@UserId, @RoleID)
    END
END
GO

ALTER PROC [dbo].[uspNewMember]    
(    
 @pFName varchar(20),    
 @pMName varchar(20),    
 @pLName varchar(20),  
 @pEmailId varchar(20),  
 @pUserId varchar(100),    
 @pPwd varchar(20),    
 @pUserType varchar(50),    
 @pUserTypeValue varchar(20)    
)    
As    
Begin    
  Declare @status bit;    
  Declare @description varchar(50);    
  Declare @agentId bigint;    
  Declare @firstName varchar(100), @middleName varchar(50), @lastName varchar(50), @emailId varchar(50), @userType varchar(20), @active bit;    
  --Select @firstName = '', @middleName = '', @lastName = '';    
    
  If Exists (Select 1 from [dbo].[LoginUsers] Where UserId=@pUserId And [Pwd]=@pPwd)    
  Begin    
   Set @status = 0;     
   Set @description = 'User alreay Exist';    
  End    
  Else    
  Begin    
      
   INSERT INTO Agent_Master([FirstName],[MiddleName],[LastName],[Email],[UserType],[Active])     
   values (@pFName,@pMName, @pLName, @pEmailId, @pUserType, 1)    
    
   Select TOP 1 @agentId=Agent_ID, @userType=UserType from [dbo].[Agent_Master] order by Agent_ID desc    
    
   INSERT INTO LoginUsers(UserId, Pwd,User_Type,Agent_ID, Active) values (@pUserId, @pPwd, @pUserTypeValue,@agentId, 1)    
    
   If (@agentId > 0)    
   Begin    
    Select @firstName = FirstName, @middleName = MiddleName, @lastName = LastName, @emailId = Email, @active = [Active] From dbo.Agent_Master Where Agent_ID=@agentId;    
   End    
   Set @status = 1;     
   Set @description = 'New User Save Sucessfully !';    
  End    
    
  Select @status As [Status], @description As [Description], @firstName As FirstName, @middleName As MiddleName, @lastName As LastName, @emailId As EmailId,     
  @userType As UserType, @agentId as Agent_ID, @active as [Active];    
End    
GO

ALTER proc [dbo].[uspProvider_GetProviderMasterList]
(
	@ProviderMasterTypeID Int
)
AS
Begin
	Select ProviderMasterDataID as ID,ProviderMasterDataDescription as [Desc] from dbo.ProviderMasterDataInfo 
	where ProviderMasterTypeID=@ProviderMasterTypeID and Is_Active=1 order by ProviderMasterDataSortOrder asc 
END
GO

ALTER PROC [dbo].[uspSaveProviderData]      
(      
 @ProviderData XML      
)      
AS      
Begin      
      
--ALTER table variable      
 Declare @tempProviderData Table(      
ProviderName Varchar(100),      
ProviderType Varchar(50),      
ProviderNPI Varchar(30),      
ProviderContact Varchar(20),      
ProviderEmailID Varchar(50),      
ProviderApplicationSubmitDate Varchar(50),      
RequestType Varchar(100),      
UserID varchar(20));    
      
--Insert data into table variable from xml query      
Insert into @tempProviderData (      
ProviderName      
,ProviderType      
,ProviderNPI      
,ProviderContact      
,ProviderEmailID      
,ProviderApplicationSubmitDate      
,RequestType      
,UserID    
)      
SELECT       
    data.value('(Name)[1]', 'Varchar(100)'),      
 data.value('(Type)[1]', 'Varchar(50)'),      
 data.value('(NPI)[1]', 'Varchar(30)'),      
 data.value('(Contact)[1]', 'Varchar(20)'),      
 data.value('(EmailID)[1]', 'Varchar(50)'),      
 data.value('(ApplicationSubmitDate)[1]', 'Varchar(50)'),      
 data.value('(RequestType)[1]', 'Varchar(100)'),      
 data.value('(USERID)[1]', 'Varchar(max)')    
 FROM @ProviderData.nodes('/Providers/Provider') AS XTbl(data)      
      
--Insert data into provider table from table variable      
Insert into dbo.ProviderInformation (      
ProviderName      
,ProviderType      
,ProviderNPI      
,ProviderContact      
,ProviderEmailID      
,ProviderApplicationSubmitDate      
,RequestType  
,ApplicationStatus  
,USERID    
,AllocationDate    
,Is_Active      
,InsertedDate      
,UpdatedDate)      
SELECT       
ProviderName      
,ProviderType      
,ProviderNPI      
,ProviderContact      
,ProviderEmailID      
,ProviderApplicationSubmitDate      
,RequestType  
,'In Waiting Queue'  
,UserID    
,getdate(),1,getdate(),getdate()      
 from @tempProviderData        
End
GO

ALTER proc [dbo].[uspSaveQaAllocationData]        
(        
  @AuditorData XML,  
  @UserId varchar(20)  
)        
AS        
Begin        
        
 --ALTER table variable        
  Declare @tempAuditorData Table(        
 ProviderName Varchar(100),  
 ProviderNPI Varchar(30),   
 ProviderType Varchar(50),        
 ApplicationStatus Varchar(20),        
 ApplicationSubmitDate Varchar(50),        
 UserID varchar(20),  
 AuditorId varchar(20));      
        
 --Insert data into table variable from xml query        
 Insert into @tempAuditorData (        
 ProviderName  
 ,ProviderNPI  
 ,ProviderType        
 ,ApplicationStatus        
 ,ApplicationSubmitDate        
 ,UserID  
 ,AuditorId  
 )        
 SELECT         
  data.value('(ProviderName)[1]', 'Varchar(100)'),        
  data.value('(ProviderNPI)[1]', 'Varchar(50)'),        
  data.value('(ProviderType)[1]', 'Varchar(30)'),        
  data.value('(ApplicationStatus)[1]', 'Varchar(20)'),        
  data.value('(ApplicationSubmitDate)[1]', 'Varchar(50)'),        
  data.value('(AgentID)[1]', 'Varchar(max)'),  
  data.value('(AuditorID)[1]', 'Varchar(max)')  
  FROM @AuditorData.nodes('/Providers/Auditor') AS XTbl(data)        
        
 --Insert data into provider table from table variable        
 Insert into dbo.Provider_Auditinfo(        
 AuditNPI        
 ,Audit_UserID        
 ,IsCompleted        
 ,AuditAssignedDate        
 ,AuditAssignedBy        
 ,Is_Active)        
 SELECT         
  ProviderNPI        
 ,AuditorId        
 ,0        
 ,GETDATE()        
 ,@UserId    
 ,1        
 from @tempAuditorData          
End
GO

ALTER proc [dbo].[uspSaveQualityAuditData]  
(  
	@UserId varchar(20),
	@ProviderNPI varchar(10),
	@AuditParameter varchar(50),
	@AuditErrorStatus bit,
	@AuditComment varchar(255) = null
)  
AS  
Begin  
	DECLARE @AUDITID INT, @AUDITPARAMETERID int

	SELECT @AUDITID = AuditInfolD FROM Provider_Auditinfo where Audit_UserID=@UserId and AuditNPI = @ProviderNPI

	SELECT @AUDITPARAMETERID = ProviderMasterInfoID  From [dbo].[ProviderMasterInfo] where ProviderMasterTypeID NOT IN (1, 2, 3) AND ProviderMasterTypeDescription = @AuditParameter
	
	IF (@AUDITID != '')
	BEGIN
		INSERT INTO Provider_AuditParametersinfo VALUES (@AUDITID, @AUDITPARAMETERID, @AuditErrorStatus, @AuditComment, 1) 
		IF(@AUDITPARAMETERID = (SELECT MAX(ProviderMasterInfoID) From [dbo].[ProviderMasterInfo] where ProviderMasterTypeID NOT IN (1, 2, 3)))
		BEGIN
		  UPDATE Provider_Auditinfo SET IsCompleted = 1, AuditCompletedDate=GetDate() WHERE AuditInfolD = @AUDITID
		END
	END
	
	
End 

GO

ALTER PROC [dbo].[uspUpdateAssignAgent]
(
	@PROVIDERNPI VARCHAR(10),
	@USERAGENT VARCHAR(20)
)
AS
BEGIN
	UPDATE PROVIDERINFORMATION SET USERID = @USERAGENT, UpdatedDate = GETDATE() WHERE PROVIDERNPI=@PROVIDERNPI; 
END
GO

ALTER PROC [dbo].[uspUpdateProviderData]     
(      
 @ProviderNPI varchar(30),      
 @ApplicationStatus Varchar(100) = null,      
 @StateApplicationForm Varchar(100) = null,      
 @SubmittedDocuments Varchar(100) = null,      
 @AlreadyCredIn24Months Varchar(100) = null,      
 @NPDB_Check Varchar(100) = null,      
 @Federal_StateOIG Varchar(100) = null,      
 @SAM Varchar(100) = null,      
 @StateLicenseVerification Varchar(100) = null,      
 @DEA_Registration Varchar(100) = null,      
 @BoardCertificationVerification Varchar(100) = null,      
 @EducationVerification Varchar(100) = null,      
 @MedicareOptOutQuery Varchar(100) = null,
 @Comments Varchar(max) = null,
 @Followup1 Varchar(max) = null,
 @Followup2 Varchar(max) = null,
 @Followup3 Varchar(max) = null,
 @CommitteeSubmitDate Varchar(max) = null,
 @CommitteeDecisionDate Varchar(max) = null,
 @UserId varchar(20),
 @UserRole varchar(50)
)     
AS     
BEGIN     
    
 IF(@UserRole = 'Admin')    
 BEGIN    
    Update dbo.ProviderInformation set ApplicationStatus=@ApplicationStatus, StateApplicationForm=@StateApplicationForm, SubmittedDocuments=@SubmittedDocuments,     
   AlreadyCredIn24Months=@AlreadyCredIn24Months, NPDB_Check=@NPDB_Check, Federal_StateOIG=@Federal_StateOIG, SAM=@SAM, StateLicenseVerification=@StateLicenseVerification,    
   DEA_Registration=@DEA_Registration, BoardCertificationVerification=@BoardCertificationVerification, EducationVerification=@EducationVerification,     
   MedicareOptOutQuery=@MedicareOptOutQuery, Comments=@Comments, CommitteeSubmitDate = FORMAT(CONVERT(date, @CommitteeSubmitDate, 110), 'dd-MMM-yy'), 
   CommitteeDecisionDate = FORMAT(CONVERT(date, @CommitteeDecisionDate, 110), 'dd-MMM-yy'), UpdatedDate=getdate() WHERE ProviderNPI=@ProviderNPI
 END
 ELSE
 BEGIN
	IF(@ApplicationStatus = 'Missing Information / Documents')    
  BEGIN    
   Update dbo.ProviderInformation set ApplicationStatus=@ApplicationStatus, StateApplicationForm=@StateApplicationForm, SubmittedDocuments=@SubmittedDocuments,     
   AlreadyCredIn24Months=@AlreadyCredIn24Months, NPDB_Check=@NPDB_Check, Federal_StateOIG=@Federal_StateOIG, SAM=@SAM, StateLicenseVerification=@StateLicenseVerification,    
   DEA_Registration=@DEA_Registration, BoardCertificationVerification=@BoardCertificationVerification, EducationVerification=@EducationVerification,     
   MedicareOptOutQuery=@MedicareOptOutQuery, Comments=@Comments, InitialRequestDate= REPLACE(CONVERT(varchar(50), CAST(GETDATE() as DATE), 6),' ','-'), UpdatedDate=getdate() WHERE ProviderNPI=@ProviderNPI    
  END    
 ELSE    
  BEGIN    
   Update dbo.ProviderInformation set ApplicationStatus=@ApplicationStatus, StateApplicationForm=@StateApplicationForm, SubmittedDocuments=@SubmittedDocuments,     
   AlreadyCredIn24Months=@AlreadyCredIn24Months, NPDB_Check=@NPDB_Check, Federal_StateOIG=@Federal_StateOIG, SAM=@SAM, StateLicenseVerification=@StateLicenseVerification,    
   DEA_Registration=@DEA_Registration, BoardCertificationVerification=@BoardCertificationVerification, EducationVerification=@EducationVerification,     
   MedicareOptOutQuery=@MedicareOptOutQuery, Comments=@Comments, UpdatedDate=getdate() WHERE ProviderNPI=@ProviderNPI    
  END 
 END
END
GO

ALTER PROC [dbo].[uspUpdateUserPassword]
 (
	@UserName  varchar(50),
	@updatedPassword varchar(50),
	@Result BIT OUTPUT
 )
 AS
 BEGIN
	SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM LoginUsers WHERE UserId = @UserName)
    BEGIN
        UPDATE LoginUsers
        SET Pwd = @updatedPassword
        WHERE UserId = @UserName;

        SET @Result = 1;
    END
    ELSE
    BEGIN
        SET @Result = 0;
    END
 END
GO
