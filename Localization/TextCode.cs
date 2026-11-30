namespace CONEX_APP.Localization;

public enum TextCode
{
    // ── Comunes ────────────────────────────────────────────────────────────
    Common_Back,
    Common_Cancel,
    Common_Save,
    Common_SaveWithIcon,
    Common_Close,
    Common_Error,
    Common_Warning,
    Common_ErrorWithDetail,          // {0}: contexto, {1}: detalle
    Common_CannotSave,
    Common_ConfirmDeletion,
    Common_ClearSearch,
    Common_AddButton,
    Common_RemoveFromListButton,
    Common_LoadUsersError,           // {0}: detalle
    Common_PdfError,                 // {0}: detalle
    Common_Waitlist,
    Common_Waitlists,
    Common_ClassFull,

    // Campos y cabeceras reutilizados
    Common_Id,
    Common_Name,
    Common_Surnames,
    Common_FirstSurname,
    Common_SecondSurname,
    Common_Dni,
    Common_Phone,
    Common_Email,
    Common_Partner,
    Common_Tutor,
    Common_Teacher,
    Common_Classroom,
    Common_Schedule,
    Common_Student,
    Common_Students,
    Common_Number,
    Common_ActivityName,

    // ── Días de la semana ──────────────────────────────────────────────────
    Day_Monday,
    Day_Tuesday,
    Day_Wednesday,
    Day_Thursday,
    Day_Friday,
    Day_Saturday,
    Day_Sunday,

    // ── Arranque de la aplicación ─────────────────────────────────────────
    App_Title,
    App_DatabaseErrorMessage,        // {0}: detalle, {1}: ruta
    App_DatabaseErrorTitle,
    App_DatabaseMovedMessage,        // {0}: ruta nueva, {1}: ruta antigua
    App_DatabaseMovedTitle,

    // ── Errores de dominio / datos ────────────────────────────────────────
    Error_ActivityFull,              // {0}: clase
    Error_ActivityNoLongerExists,
    Error_UserNoLongerExists,
    Error_ActivityNotFoundById,      // {0}: id
    Error_UserNotFoundById,          // {0}: id
    Error_SchemaResourceNotFound,    // {0}: recurso
    Error_NegativeCapacity,
    Error_CapacityBelowEnrolled,     // {0}: alumnos inscritos
    Error_DuplicateActivity,         // {0}: nombre
    Error_DuplicateActivityOther,    // {0}: nombre
    Error_DuplicateUser,             // {0}: nombre completo
    Error_DuplicateUserOther,        // {0}: nombre completo
    Error_UserAlreadyEnrolled,       // {0}: clase
    Error_UserAlreadyInWaitlist,     // {0}: clase
    Error_ActivityHasFreeSeats,      // {0}: clase
    Error_LogoNotFound,

    // ── Inicio ────────────────────────────────────────────────────────────
    Home_Title,
    Home_Users,
    Home_Classes,
    Home_Settings,
    Home_Instructions,
    Home_Exit,

    // ── Instrucciones ─────────────────────────────────────────────────────
    Instructions_Header,
    Instructions_Intro,
    Instructions_Navigation_Title,
    Instructions_Navigation_Body,
    Instructions_Users_Title,
    Instructions_Users_Body,
    Instructions_Renewals_Title,
    Instructions_Renewals_Body,
    Instructions_Classes_Title,
    Instructions_Classes_Body,
    Instructions_Waitlist_Title,
    Instructions_Waitlist_Body,
    Instructions_Documents_Title,
    Instructions_Documents_Body,
    Instructions_Reports_Title,
    Instructions_Reports_Body,
    Instructions_Settings_Title,
    Instructions_Settings_Body,
    Instructions_Data_Title,
    Instructions_Data_Body,

    // ── Tabla de clases ───────────────────────────────────────────────────
    Activities_Header,
    Activities_GoToUsers,
    Activities_Add,
    Activities_Delete,
    Activities_PrintAttendance,
    Activities_SearchTooltip,
    Activities_ColSchedule,
    Activities_ColOccupancy,
    Activities_ColWaitlist,
    Activities_OccupancyUnlimited,   // {0}: apuntados
    Activities_OccupancyFull,        // {0}: ocupación
    Activities_DisplayLabelFull,     // {0}: nombre, {1}: en espera
    Activities_LoadError,            // {0}: detalle
    Activities_DeleteConfirm,        // {0}: clase, {1}: detalles
    Activities_DeleteDetails,        // {0}: alumnos, {1}: en espera
    Activities_DeleteError,          // {0}: detalle

    // ── Ficha de clase ────────────────────────────────────────────────────
    AddActivity_TitleNew,
    AddActivity_TitleEdit,
    AddActivity_NameLabel,
    AddActivity_TutorLabel,
    AddActivity_ClassroomLabel,
    AddActivity_MaxStudentsLabel,
    AddActivity_ScheduleLabel,
    AddActivity_EnrolledLabel,
    AddActivity_RemoveStudentButton,
    AddActivity_WaitlistLabel,
    AddActivity_WaitlistOrderHint,
    AddActivity_AddToWaitlistLabel,
    AddActivity_CloseTooltip,
    AddActivity_RemoveStudentConfirm,     // {0}: alumno
    AddActivity_RemoveStudentTitle,
    AddActivity_RemoveStudentError,
    AddActivity_RemoveWaitlistConfirm,    // {0}: persona
    AddActivity_RemoveWaitlistTitle,
    AddActivity_RemoveWaitlistError,
    AddActivity_FreeSeatsMessage,         // {0}: ocupación, {1}: usuario
    AddActivity_FreeSeatsTitle,
    AddActivity_AddToWaitlistError,
    AddActivity_RefreshError,             // {0}: detalle
    AddActivity_DuplicateTitle,
    AddActivity_SaveError,                // {0}: detalle

    // ── Tabla de usuarios ─────────────────────────────────────────────────
    Users_GoToClasses,
    Users_Add,
    Users_Delete,
    Users_Renew,
    Users_RenewTooltip,
    Users_PrintBadge,
    Users_PrintRegistrationForm,
    Users_PrintReceipt,
    Users_Settings,
    Users_LegendExpiringSoon,
    Users_LegendExpired,
    Users_SearchTooltip,
    Users_ColLastRenewal,
    Users_ColNextRenewal,
    Users_NoRenewals,
    Users_DeleteConfirmSingle,       // {0}: nombre, {1}: apellido
    Users_DeleteConfirmMany,         // {0}: número, {1}: lista
    Users_DeleteError,               // {0}: detalle
    Users_RenewalWindowTitle,        // {0}: nombre, {1}: apellido, {2}: contador
    Users_RenewalError,              // {0}: detalle
    Users_NoRenewalsSingle,
    Users_NoRenewalsMany,
    Users_NoRenewalsMessage,         // {0}: intro, {1}: lista
    Users_ReceiptError,              // {0}: lista de errores
    Users_DocumentBadge,
    Users_DocumentRegistrationForm,
    Users_DocumentError,             // {0}: documento, {1}: lista de errores

    // ── Ficha de usuario ──────────────────────────────────────────────────
    AddUser_TitleNew,
    AddUser_TitleEdit,
    AddUser_NameLabel,
    AddUser_FirstSurnameLabel,
    AddUser_SecondSurnameLabel,
    AddUser_IdCardLabel,
    AddUser_PhoneLabel,
    AddUser_EmailLabel,
    AddUser_AddressLabel,
    AddUser_TownLabel,
    AddUser_IsPartner,
    AddUser_IsTutor,
    AddUser_AddToClassLabel,
    AddUser_AddToClassTooltip,
    AddUser_FullClassesHint,
    AddUser_EnrolledClassesLabel,
    AddUser_RemoveFromClassButton,
    AddUser_InWaitlistLabel,
    AddUser_RequiredFieldsHint,
    AddUser_WaitlistPosition,        // {0}: posición
    AddUser_WaitlistPending,
    AddUser_LoadClassesError,        // {0}: detalle
    AddUser_WaitingOne,
    AddUser_WaitingMany,             // {0}: número
    AddUser_ClassFullMessage,        // {0}: clase, {1}: ocupación, {2}: personas en espera
    AddUser_WaitlistWarnings,        // {0}: lista
    AddUser_SaveError,               // {0}: detalle
    Validation_NameRequired,
    Validation_SurnameRequired,
    Validation_IdCardRequired,
    Validation_EmailInvalid,

    // ── Lista de espera (promoción) ──────────────────────────────────────
    Promotion_OnlyOne,
    Promotion_OneRemaining,
    Promotion_ManyRemaining,         // {0}: número
    Promotion_Message,               // {0}: clase, {1}: usuario, {2}: restantes
    Promotion_Title,
    Promotion_EnrollError,           // {0}: detalle

    // ── Selección de clases para el recibo ────────────────────────────────
    RenewalSelection_WindowTitle,
    RenewalSelection_Header,
    RenewalSelection_Description,
    RenewalSelection_Empty,
    RenewalSelection_TutorFormat,    // {0}: tutor
    RenewalSelection_Confirm,

    // ── Ajustes ───────────────────────────────────────────────────────────
    Settings_WindowTitle,
    Settings_Header,
    Settings_RenewalPeriod,
    Settings_RenewalCost,
    Settings_ClassCost,
    Settings_LoadError,              // {0}: detalle
    Settings_InvalidPeriod,
    Settings_Saved,
    Settings_SaveError,              // {0}: detalle

    // ── Sección de listados ───────────────────────────────────────────────
    Reports_Section,
    Reports_Prompt,
    Reports_PrintPartners,
    Reports_PrintTutors,
    Reports_PrintTotalClasses,
    Reports_PrintUsersPerClass,
    Reports_PrintWaitlists,
    Reports_GenerateError,           // {0}: detalle

    // ── PDF: comunes ──────────────────────────────────────────────────────
    Pdf_Page,
    Pdf_Of,
    Pdf_GeneratedAt,                 // {0}: fecha
    Pdf_AssociationName,
    Pdf_IdCardNie,
    Pdf_FirstSurname,
    Pdf_SecondSurname,
    Pdf_Email,
    Pdf_Address,
    Pdf_Town,
    Pdf_MemberSignature,
    Pdf_MemberNumber,
    Pdf_PartnerTutor,

    // ── PDF: hoja de asistencia ───────────────────────────────────────────
    Attendance_FilePrefix,
    Attendance_Title,                // {0}: clase
    Attendance_Day,
    Attendance_Time,
    Attendance_Classroom,
    Attendance_Teacher,
    Attendance_NoStudents,

    // ── PDF: listados ─────────────────────────────────────────────────────
    Report_PartnersTitle,
    Report_PartnersFilePrefix,
    Report_TutorsTitle,
    Report_TutorsFilePrefix,
    Report_TotalClassesTitle,
    Report_TotalClassesFilePrefix,
    Report_UsersPerClassTitle,
    Report_UsersPerClassFilePrefix,
    Report_WaitlistsTitle,
    Report_WaitlistsFilePrefix,
    Report_EmailHeader,
    Report_TownHeader,
    Report_ClassInfo,                // {0}: aula, {1}: horario, {2}: alumnos
    Report_NoStudentsEnrolled,
    Report_WaitlistsEmpty,
    Report_WaitlistClassInfo,        // {0}: aula, {1}: horario, {2}: plazas, {3}: en espera
    Report_Person,
    Report_JoinedAt,

    // ── PDF: carnet ───────────────────────────────────────────────────────
    Badge_FilePrefix,
    Badge_Number,                    // {0}: id

    // ── PDF: hoja de inscripción ──────────────────────────────────────────
    RegForm_FilePrefix,
    RegForm_Title,
    RegForm_SectionPersonal,
    RegForm_SectionActivities,
    RegForm_SectionSignature,
    RegForm_Disclaimer,
    RegForm_NoActivities,
    RegForm_ActivityItem,            // {0}: id
    RegForm_Date,                    // {0}: fecha
    RegForm_AssociationSignature,
    RegForm_Footer,                  // {0}: nº socio, {1}: fecha

    // ── PDF: recibo de renovación ─────────────────────────────────────────
    Receipt_FilePrefix,
    Receipt_Title,
    Receipt_SectionMemberData,
    Receipt_SectionConcept,
    Receipt_Description,
    Receipt_Amount,
    Receipt_Total,
    Receipt_AssociationSignature,
    Receipt_Number,
    Receipt_RenewalDate,
    Receipt_ValidUntil,
    Receipt_FullName,
    Receipt_Type,
    Receipt_Period,                  // {0}: desde, {1}: hasta
    Receipt_Class,                   // {0}: clase
    Receipt_FeeAnnual,
    Receipt_FeeMonthly,
    Receipt_FeeMonths,               // {0}: meses
    Receipt_Fee,
    Receipt_Footer,                  // {0}: fecha, {1}: asociación
}
