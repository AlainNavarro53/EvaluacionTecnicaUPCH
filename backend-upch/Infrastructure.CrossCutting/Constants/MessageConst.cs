namespace Infrastructure.CrossCutting.Constants;

public static class MessageConst
{
    public const string InvalidCredentialsErrorMessage = "El nombre de usuario o contraseña incorrectos.";
    public const string CredentialInactive = "El acceso ha sido denegado. Tu cuenta está inactiva.";
    public const string LoginBanksInactive = "El acceso ha sido denegado. Tu cuenta no está asociada a un banco.";
    public const string LoginBankNotFound = "El acceso ha sido denegado. El banco seleccionado no está disponible.";
    public const string UserNotFoundInActiveDirectory = "User not found in Active Directory";
    public const string MustRegisterDefaultRoleForNewUsers = "You must register a default role for new users.";
    public const string TheSheetNameWasNotFoundInTheExcelFile = "The sheet name was not found in the Excel file.";
    public const string ExcelColumnNamesAreNotValid = "Incorrect Excel format, the Excel column names are not valid";
    public const string NoImportableDataFound = "No importable data found";
    public const string CodeDocumentAlreadyExist = "El código ingresado ya se encuentra registrado.";

    public const string CourtNameUnique = "El nombre de juzgado ya existe";
    public const string GoalRangeColorInvalid = "Rango para semaforización invalido";
    public const string MasterDetailNameUnique = "El valor del detalle de la tabla general ya existe";
    public const string StageConfigurationUnique = "La configuración de etapas para el banco seleccionado ya existe";

    public const string TheEnteredValueWasNotFoundInTheMasterTable =
        "The entered value '{ValueEntered}' in the column '{ColumnName}' was not found in the master table.";

    public const string ThevalueEnteredInTheColumnIsInvalid =
        "The value entered '{ValueEntered}' in the column '{ColumnName}' is not valid.";

    public const string FieldMaxLength = "The field {FieldName} should have a maximum of {MaxLength} characters.";
    public const string FieldIsRequired = "The field {FieldName} is required.";

    public const string AuditInformReferenceIssuesRecommendationsInvalid =
        "The audit inform reference '{AuditInformReference}' in the issues and recommendations sheet is invalid.";

    public const string IssueRecommendationReferenceGoodPracticeObservedInvalid =
        "The reference '{IssueRecommendationReference}' to issues and recommendations was not found in the good practice observed sheet.";

    public const string IssueRecommendationReferenceAuditFindingInvalid =
        "The reference '{IssueRecommendationReference}' to issues and recommendations was not found in the audit finding sheet.";

    public const string UsernameForAuditFindingsIsNotRegistered =
        "The username {UserName} for audit findings is not registered";

    public const string SubdomainIsNotRelatedToTheDomain =
        "The subdomain {Subdomain} is not related to the domain {Domain}";

    public const string ThisRecordHasExistingDetails = "This record has existing details";
    public const string TheCountryIsAlreadyRelatedToARegion = "The country is already related to a region";
    public const string TheSubDomainIsAlreadyRelatedToARegion = "The subdomain is already related to a domain";

    public const string ProcessSuccessfullyCompleted = "El proceso se completó correctamente.";
    public const string ProcessIncompleted = "ProcessIncompleted";
    public const string TheEnteredValueAlreadyExists = "TheEnteredValueAlreadyExists";
    public const string RecordNotFound = "RecordNotFound";
    public const string TheCountryIsNotRegistered = "TheCountryIsNotRegistered";
    public const string FirstYouMustRegisterTheLineManager = "FirstYouMustRegisterTheLineManager";
    public const string TheSelectedUserIsAlreadyRegistered = "TheSelectedUserIsAlreadyRegistered";
    public const string TheRoleNameIsAlreadyRegistered = "El nombre del rol ya existe.";
    public const string ReferenceIsAlreadyRegistered = "ReferenceIsAlreadyRegistered";
    public const string FileNotFound = "FileNotFound";
    public const string OnlyLetterIssueRecommendation = "OnlyLetterIssueRecommendation";
    public const string OnlyDigitGoodPractice = "OnlyDigitGoodPractice";
    public const string OnlyDigitAuditFinding = "OnlyDigitAuditFinding";
    public const string DuplicateOrderIssueRecommendation = "DuplicateOrderIssueRecommendation";
    public const string DuplicateDomainIssueRecommendation = "DuplicateDomainIssueRecommendation";
    public const string DuplicateOrderGoodPracticeImportExcel = "DuplicateOrderGoodPracticeImportExcel";
    public const string DuplicateSubdomainGoodPracticeImportExcel = "DuplicateSubdomainGoodPracticeImportExcel";
    public const string AuditInformIsAlreadyCompleted = "AuditInformIsAlreadyCompleted";

    public const string ErrorImportExcelBecauseThereAreOngoingAuditFindings =
        "ErrorImportExcelBecauseThereAreOngoingAuditFindings";

    public const string ErrorImportExcelBecauseThereAreCompleteIssueRecommendation =
        "ErrorImportExcelBecauseThereAreCompleteIssueRecommendation";

    public const string DuplicateOrderAuditFindingImportExcel = "DuplicateOrderAuditFindingImportExcel";
    public const string DuplicateSubdomainAuditFindingImportExcel = "DuplicateSubdomainAuditFindingImportExcel";

    public const string YouMustRegisterAtLeastOneIssueAndRecommendation =
        "YouMustRegisterAtLeastOneIssueAndRecommendation";

    public const string IssueRecommendationMissingGoodPracticeImportExcel =
        "IssueRecommendationMissingGoodPracticeImportExcel";

    public const string IncorrectHeaderDataWasFoundInTheAuditReportInTheExcelFile =
        "IncorrectHeaderDataWasFoundInTheAuditReportInTheExcelFile";

    public const string AlreadyRegisteredSelectedDomainIssueRecommendation =
        "AlreadyRegisteredSelectedDomainIssueRecommendation";

    public const string ErrorDeletedTheAuditFinding = "ErrorDeletedTheAuditFinding";
    public const string ErrorDeletedIssueRecommendationGoodPracticed = "ErrorDeletedIssueRecommendationGoodPracticed";
    public const string ErrorDeletedIssueRecommendationAuditFinding = "ErrorDeletedIssueRecommendationAuditFinding";

    public const string ConfirmChangeDomainIssueRecommendationGoodPracticed =
        "ConfirmChangeDomainIssueRecommendationGoodPracticed";

    public const string ConfirmChangeDomainIssueRecommendationAuditFinding =
        "ConfirmChangeDomainIssueRecommendationAuditFinding";

    public const string SubStateConfigurationUnique =
        "La configuración de sub etapas para el banco seleccionado ya existe";

    public const string EventTitleUnique = "El título del evento ya existe";

    public const string EventStartDateAndEndDateUnique =
        "La fecha y la hora inicio y final ya asido asignado a un evento";

    public const string Ok = "Ok";
    public const string Exist = "Exist";
    public const string JudicialProcessExist = "❌ Se está creando un proceso duplicado ¿Desea continuar?'";
}