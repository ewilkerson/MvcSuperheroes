
    USE [SuperheroesDb]
    GO

    SET ANSI_NULLS ON
    GO
    SET QUOTED_IDENTIFIER ON
    GO


    
    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminInsertAlignmentById]
    @AlignmentId [int] OUTPUT,
@AlignmentName [varchar](10),
@AlignmentActiveYesNo [bit],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @CreateDate datetime = GETDATE();

    INSERT INTO [dbo].[Alignment] ([AlignmentName],[AlignmentActiveYesNo], [CreateUserName], [CreateFullName], [CreateDate], [UpdateUserName], [UpdateFullName]) VALUES (@AlignmentName,@AlignmentActiveYesNo, @UpdateUserName, @UpdateFullName, @CreateDate, @UpdateUserName, @UpdateFullName);

    
SET @AlignmentId = SCOPE_IDENTITY();

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminUpdateAlignmentById]
    @AlignmentId [int],
@AlignmentName [varchar](10),
@AlignmentActiveYesNo [bit],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @UpdateDate datetime = GETDATE();

    UPDATE [dbo].[Alignment] SET
    [AlignmentName] = @AlignmentName,
[AlignmentActiveYesNo] = @AlignmentActiveYesNo,

    [UpdateUserName] = @UpdateUserName,
    [UpdateFullName] = @UpdateFullName,
    [UpdateDate] = @UpdateDate
    WHERE [AlignmentId] = @AlignmentId;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminDeleteAlignmentById]
    @AlignmentId [int],
    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DELETE FROM [dbo].[Alignment]
    WHERE [AlignmentId] = @AlignmentId;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO
  


    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminInsertAttributeById]
    @AttributeId [int] OUTPUT,
@AttributeName [varchar](200),
@AttributeActiveYesNo [bit],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @CreateDate datetime = GETDATE();

    INSERT INTO [dbo].[Attribute] ([AttributeName],[AttributeActiveYesNo], [CreateUserName], [CreateFullName], [CreateDate], [UpdateUserName], [UpdateFullName]) VALUES (@AttributeName,@AttributeActiveYesNo, @UpdateUserName, @UpdateFullName, @CreateDate, @UpdateUserName, @UpdateFullName);

    
SET @AttributeId = SCOPE_IDENTITY();

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminUpdateAttributeById]
    @AttributeId [int],
@AttributeName [varchar](200),
@AttributeActiveYesNo [bit],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @UpdateDate datetime = GETDATE();

    UPDATE [dbo].[Attribute] SET
    [AttributeName] = @AttributeName,
[AttributeActiveYesNo] = @AttributeActiveYesNo,

    [UpdateUserName] = @UpdateUserName,
    [UpdateFullName] = @UpdateFullName,
    [UpdateDate] = @UpdateDate
    WHERE [AttributeId] = @AttributeId;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminDeleteAttributeById]
    @AttributeId [int],
    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DELETE FROM [dbo].[Attribute]
    WHERE [AttributeId] = @AttributeId;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO
  


    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminInsertColourById]
    @ColourId [int] OUTPUT,
@ColourName [varchar](20),
@ColourActiveYesNo [bit],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @CreateDate datetime = GETDATE();

    INSERT INTO [dbo].[Colour] ([ColourName],[ColourActiveYesNo], [CreateUserName], [CreateFullName], [CreateDate], [UpdateUserName], [UpdateFullName]) VALUES (@ColourName,@ColourActiveYesNo, @UpdateUserName, @UpdateFullName, @CreateDate, @UpdateUserName, @UpdateFullName);

    
SET @ColourId = SCOPE_IDENTITY();

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminUpdateColourById]
    @ColourId [int],
@ColourName [varchar](20),
@ColourActiveYesNo [bit],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @UpdateDate datetime = GETDATE();

    UPDATE [dbo].[Colour] SET
    [ColourName] = @ColourName,
[ColourActiveYesNo] = @ColourActiveYesNo,

    [UpdateUserName] = @UpdateUserName,
    [UpdateFullName] = @UpdateFullName,
    [UpdateDate] = @UpdateDate
    WHERE [ColourId] = @ColourId;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminDeleteColourById]
    @ColourId [int],
    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DELETE FROM [dbo].[Colour]
    WHERE [ColourId] = @ColourId;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO
  


    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminInsertGenderById]
    @GenderId [int] OUTPUT,
@GenderName [varchar](20),
@GenderActiveYesNo [bit],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @CreateDate datetime = GETDATE();

    INSERT INTO [dbo].[Gender] ([GenderName],[GenderActiveYesNo], [CreateUserName], [CreateFullName], [CreateDate], [UpdateUserName], [UpdateFullName]) VALUES (@GenderName,@GenderActiveYesNo, @UpdateUserName, @UpdateFullName, @CreateDate, @UpdateUserName, @UpdateFullName);

    
SET @GenderId = SCOPE_IDENTITY();

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminUpdateGenderById]
    @GenderId [int],
@GenderName [varchar](20),
@GenderActiveYesNo [bit],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @UpdateDate datetime = GETDATE();

    UPDATE [dbo].[Gender] SET
    [GenderName] = @GenderName,
[GenderActiveYesNo] = @GenderActiveYesNo,

    [UpdateUserName] = @UpdateUserName,
    [UpdateFullName] = @UpdateFullName,
    [UpdateDate] = @UpdateDate
    WHERE [GenderId] = @GenderId;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminDeleteGenderById]
    @GenderId [int],
    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DELETE FROM [dbo].[Gender]
    WHERE [GenderId] = @GenderId;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO
  


    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminInsertHeroAttributeById]
    @HeroAttributeId [int] OUTPUT,
@Hero_id [int],
@Attribute_id [int],
@Attribute_value [int],
@HeroAttributeActiveYesNo [bit],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @CreateDate datetime = GETDATE();

    INSERT INTO [dbo].[HeroAttribute] ([Hero_id],[Attribute_id],[Attribute_value],[HeroAttributeActiveYesNo], [CreateUserName], [CreateFullName], [CreateDate], [UpdateUserName], [UpdateFullName]) VALUES (@Hero_id,@Attribute_id,@Attribute_value,@HeroAttributeActiveYesNo, @UpdateUserName, @UpdateFullName, @CreateDate, @UpdateUserName, @UpdateFullName);

    
SET @HeroAttributeId = SCOPE_IDENTITY();

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminUpdateHeroAttributeById]
    @HeroAttributeId [int],
@Hero_id [int],
@Attribute_id [int],
@Attribute_value [int],
@HeroAttributeActiveYesNo [bit],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @UpdateDate datetime = GETDATE();

    UPDATE [dbo].[HeroAttribute] SET
    [Hero_id] = @Hero_id,
[Attribute_id] = @Attribute_id,
[Attribute_value] = @Attribute_value,
[HeroAttributeActiveYesNo] = @HeroAttributeActiveYesNo,

    [UpdateUserName] = @UpdateUserName,
    [UpdateFullName] = @UpdateFullName,
    [UpdateDate] = @UpdateDate
    WHERE [HeroAttributeId] = @HeroAttributeId;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminDeleteHeroAttributeById]
    @HeroAttributeId [int],
    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DELETE FROM [dbo].[HeroAttribute]
    WHERE [HeroAttributeId] = @HeroAttributeId;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO
  


    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminInsertHeroPowerById]
    @HeroPowerId [int] OUTPUT,
@Hero_id [int],
@Power_id [int],
@HeroPowerActiveYesNo [bit],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @CreateDate datetime = GETDATE();

    INSERT INTO [dbo].[HeroPower] ([Hero_id],[Power_id],[HeroPowerActiveYesNo], [CreateUserName], [CreateFullName], [CreateDate], [UpdateUserName], [UpdateFullName]) VALUES (@Hero_id,@Power_id,@HeroPowerActiveYesNo, @UpdateUserName, @UpdateFullName, @CreateDate, @UpdateUserName, @UpdateFullName);

    
SET @HeroPowerId = SCOPE_IDENTITY();

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminUpdateHeroPowerById]
    @HeroPowerId [int],
@Hero_id [int],
@Power_id [int],
@HeroPowerActiveYesNo [bit],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @UpdateDate datetime = GETDATE();

    UPDATE [dbo].[HeroPower] SET
    [Hero_id] = @Hero_id,
[Power_id] = @Power_id,
[HeroPowerActiveYesNo] = @HeroPowerActiveYesNo,

    [UpdateUserName] = @UpdateUserName,
    [UpdateFullName] = @UpdateFullName,
    [UpdateDate] = @UpdateDate
    WHERE [HeroPowerId] = @HeroPowerId;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminDeleteHeroPowerById]
    @HeroPowerId [int],
    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DELETE FROM [dbo].[HeroPower]
    WHERE [HeroPowerId] = @HeroPowerId;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO
  


    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminInsertLoadUserInfoById]
    @UserInfoID [int] OUTPUT,
@UserInfoUserIdentityName [nvarchar](50),
@UserInfoUserName [nvarchar](50),
@UserInfoFullName [nvarchar](50),
@UserInfoEmailAddress [nvarchar](50),
@UserInfoJobTitle [nvarchar](50),
@UserInfoActiveYesNo [bit],
@UserInfoAccessLevelID [int],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @CreateDate datetime = GETDATE();

    INSERT INTO [dbo].[LoadUserInfo] ([UserInfoUserIdentityName],[UserInfoUserName],[UserInfoFullName],[UserInfoEmailAddress],[UserInfoJobTitle],[UserInfoActiveYesNo],[UserInfoAccessLevelID], [CreateUserName], [CreateFullName], [CreateDate], [UpdateUserName], [UpdateFullName]) VALUES (@UserInfoUserIdentityName,@UserInfoUserName,@UserInfoFullName,@UserInfoEmailAddress,@UserInfoJobTitle,@UserInfoActiveYesNo,@UserInfoAccessLevelID, @UpdateUserName, @UpdateFullName, @CreateDate, @UpdateUserName, @UpdateFullName);

    
SET @UserInfoID = SCOPE_IDENTITY();

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminUpdateLoadUserInfoById]
    @UserInfoID [int],
@UserInfoUserIdentityName [nvarchar](50),
@UserInfoUserName [nvarchar](50),
@UserInfoFullName [nvarchar](50),
@UserInfoEmailAddress [nvarchar](50),
@UserInfoJobTitle [nvarchar](50),
@UserInfoActiveYesNo [bit],
@UserInfoAccessLevelID [int],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @UpdateDate datetime = GETDATE();

    UPDATE [dbo].[LoadUserInfo] SET
    [UserInfoUserIdentityName] = @UserInfoUserIdentityName,
[UserInfoUserName] = @UserInfoUserName,
[UserInfoFullName] = @UserInfoFullName,
[UserInfoEmailAddress] = @UserInfoEmailAddress,
[UserInfoJobTitle] = @UserInfoJobTitle,
[UserInfoActiveYesNo] = @UserInfoActiveYesNo,
[UserInfoAccessLevelID] = @UserInfoAccessLevelID,

    [UpdateUserName] = @UpdateUserName,
    [UpdateFullName] = @UpdateFullName,
    [UpdateDate] = @UpdateDate
    WHERE [UserInfoID] = @UserInfoID;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminDeleteLoadUserInfoById]
    @UserInfoID [int],
    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DELETE FROM [dbo].[LoadUserInfo]
    WHERE [UserInfoID] = @UserInfoID;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO
  


    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminInsertPublisherById]
    @PublisherId [int] OUTPUT,
@Publisher_name [varchar](50),
@PublisherActiveYesNo [bit],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @CreateDate datetime = GETDATE();

    INSERT INTO [dbo].[Publisher] ([Publisher_name],[PublisherActiveYesNo], [CreateUserName], [CreateFullName], [CreateDate], [UpdateUserName], [UpdateFullName]) VALUES (@Publisher_name,@PublisherActiveYesNo, @UpdateUserName, @UpdateFullName, @CreateDate, @UpdateUserName, @UpdateFullName);

    
SET @PublisherId = SCOPE_IDENTITY();

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminUpdatePublisherById]
    @PublisherId [int],
@Publisher_name [varchar](50),
@PublisherActiveYesNo [bit],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @UpdateDate datetime = GETDATE();

    UPDATE [dbo].[Publisher] SET
    [Publisher_name] = @Publisher_name,
[PublisherActiveYesNo] = @PublisherActiveYesNo,

    [UpdateUserName] = @UpdateUserName,
    [UpdateFullName] = @UpdateFullName,
    [UpdateDate] = @UpdateDate
    WHERE [PublisherId] = @PublisherId;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminDeletePublisherById]
    @PublisherId [int],
    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DELETE FROM [dbo].[Publisher]
    WHERE [PublisherId] = @PublisherId;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO
  


    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminInsertRaceById]
    @RaceId [int] OUTPUT,
@RaceName [varchar](100),
@RaceActiveYesNo [bit],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @CreateDate datetime = GETDATE();

    INSERT INTO [dbo].[Race] ([RaceName],[RaceActiveYesNo], [CreateUserName], [CreateFullName], [CreateDate], [UpdateUserName], [UpdateFullName]) VALUES (@RaceName,@RaceActiveYesNo, @UpdateUserName, @UpdateFullName, @CreateDate, @UpdateUserName, @UpdateFullName);

    
SET @RaceId = SCOPE_IDENTITY();

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminUpdateRaceById]
    @RaceId [int],
@RaceName [varchar](100),
@RaceActiveYesNo [bit],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @UpdateDate datetime = GETDATE();

    UPDATE [dbo].[Race] SET
    [RaceName] = @RaceName,
[RaceActiveYesNo] = @RaceActiveYesNo,

    [UpdateUserName] = @UpdateUserName,
    [UpdateFullName] = @UpdateFullName,
    [UpdateDate] = @UpdateDate
    WHERE [RaceId] = @RaceId;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminDeleteRaceById]
    @RaceId [int],
    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DELETE FROM [dbo].[Race]
    WHERE [RaceId] = @RaceId;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO
  


    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminInsertSuperHeroById]
    @SuperHeroId [int] OUTPUT,
@SuperHeroUserInfoStatusID [int],
@SuperHeroUserInfoCompanyID [int],
@SuperHero_name [varchar](200),
@Full_name [varchar](200),
@Gender_id [int],
@Eye_colour_id [int],
@Hair_colour_id [int],
@Skin_colour_id [int],
@Race_id [int],
@Publisher_id [int],
@Alignment_id [int],
@Height_cm [int],
@Weight_kg [int],
@SuperHeroActiveYesNo [bit],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @CreateDate datetime = GETDATE();

    INSERT INTO [dbo].[SuperHero] ([SuperHeroUserInfoStatusID],[SuperHeroUserInfoCompanyID],[SuperHero_name],[Full_name],[Gender_id],[Eye_colour_id],[Hair_colour_id],[Skin_colour_id],[Race_id],[Publisher_id],[Alignment_id],[Height_cm],[Weight_kg],[SuperHeroActiveYesNo], [CreateUserName], [CreateFullName], [CreateDate], [UpdateUserName], [UpdateFullName]) VALUES (@SuperHeroUserInfoStatusID,@SuperHeroUserInfoCompanyID,@SuperHero_name,@Full_name,@Gender_id,@Eye_colour_id,@Hair_colour_id,@Skin_colour_id,@Race_id,@Publisher_id,@Alignment_id,@Height_cm,@Weight_kg,@SuperHeroActiveYesNo, @UpdateUserName, @UpdateFullName, @CreateDate, @UpdateUserName, @UpdateFullName);

    
SET @SuperHeroId = SCOPE_IDENTITY();

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminUpdateSuperHeroById]
    @SuperHeroId [int],
@SuperHeroUserInfoStatusID [int],
@SuperHeroUserInfoCompanyID [int],
@SuperHero_name [varchar](200),
@Full_name [varchar](200),
@Gender_id [int],
@Eye_colour_id [int],
@Hair_colour_id [int],
@Skin_colour_id [int],
@Race_id [int],
@Publisher_id [int],
@Alignment_id [int],
@Height_cm [int],
@Weight_kg [int],
@SuperHeroActiveYesNo [bit],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @UpdateDate datetime = GETDATE();

    UPDATE [dbo].[SuperHero] SET
    [SuperHeroUserInfoStatusID] = @SuperHeroUserInfoStatusID,
[SuperHeroUserInfoCompanyID] = @SuperHeroUserInfoCompanyID,
[SuperHero_name] = @SuperHero_name,
[Full_name] = @Full_name,
[Gender_id] = @Gender_id,
[Eye_colour_id] = @Eye_colour_id,
[Hair_colour_id] = @Hair_colour_id,
[Skin_colour_id] = @Skin_colour_id,
[Race_id] = @Race_id,
[Publisher_id] = @Publisher_id,
[Alignment_id] = @Alignment_id,
[Height_cm] = @Height_cm,
[Weight_kg] = @Weight_kg,
[SuperHeroActiveYesNo] = @SuperHeroActiveYesNo,

    [UpdateUserName] = @UpdateUserName,
    [UpdateFullName] = @UpdateFullName,
    [UpdateDate] = @UpdateDate
    WHERE [SuperHeroId] = @SuperHeroId;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminDeleteSuperHeroById]
    @SuperHeroId [int],
    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DELETE FROM [dbo].[SuperHero]
    WHERE [SuperHeroId] = @SuperHeroId;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO
  


    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminInsertSuperHeroApproveById]
    @SuperHeroApproveID [int] OUTPUT,
@SuperHeroId [int],
@UserInfoID [int],
@UserInfoJobTitle [nvarchar](50),

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @CreateDate datetime = GETDATE();

    INSERT INTO [dbo].[SuperHeroApprove] ([SuperHeroId],[UserInfoID],[UserInfoJobTitle], [CreateUserName], [CreateFullName], [CreateDate], [UpdateUserName], [UpdateFullName]) VALUES (@SuperHeroId,@UserInfoID,@UserInfoJobTitle, @UpdateUserName, @UpdateFullName, @CreateDate, @UpdateUserName, @UpdateFullName);

    
SET @SuperHeroApproveID = SCOPE_IDENTITY();

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminUpdateSuperHeroApproveById]
    @SuperHeroApproveID [int],
@SuperHeroId [int],
@UserInfoID [int],
@UserInfoJobTitle [nvarchar](50),

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @UpdateDate datetime = GETDATE();

    UPDATE [dbo].[SuperHeroApprove] SET
    [SuperHeroId] = @SuperHeroId,
[UserInfoID] = @UserInfoID,
[UserInfoJobTitle] = @UserInfoJobTitle,

    [UpdateUserName] = @UpdateUserName,
    [UpdateFullName] = @UpdateFullName,
    [UpdateDate] = @UpdateDate
    WHERE [SuperHeroApproveID] = @SuperHeroApproveID;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminDeleteSuperHeroApproveById]
    @SuperHeroApproveID [int],
    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DELETE FROM [dbo].[SuperHeroApprove]
    WHERE [SuperHeroApproveID] = @SuperHeroApproveID;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO
  


    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminInsertSuperHeroLogById]
    @SuperHeroLogID [int] OUTPUT,
@SuperHeroId [int],
@LogMessage [varchar](2000),

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @CreateDate datetime = GETDATE();

    INSERT INTO [dbo].[SuperHeroLog] ([SuperHeroId],[LogMessage], [CreateUserName], [CreateFullName], [CreateDate], [UpdateUserName], [UpdateFullName]) VALUES (@SuperHeroId,@LogMessage, @UpdateUserName, @UpdateFullName, @CreateDate, @UpdateUserName, @UpdateFullName);

    
SET @SuperHeroLogID = SCOPE_IDENTITY();

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminUpdateSuperHeroLogById]
    @SuperHeroLogID [int],
@SuperHeroId [int],
@LogMessage [varchar](2000),

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @UpdateDate datetime = GETDATE();

    UPDATE [dbo].[SuperHeroLog] SET
    [SuperHeroId] = @SuperHeroId,
[LogMessage] = @LogMessage,

    [UpdateUserName] = @UpdateUserName,
    [UpdateFullName] = @UpdateFullName,
    [UpdateDate] = @UpdateDate
    WHERE [SuperHeroLogID] = @SuperHeroLogID;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminDeleteSuperHeroLogById]
    @SuperHeroLogID [int],
    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DELETE FROM [dbo].[SuperHeroLog]
    WHERE [SuperHeroLogID] = @SuperHeroLogID;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO
  


    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminInsertSuperPowerById]
    @SuperPowerId [int] OUTPUT,
@Power_name [varchar](200),
@SuperPowerActiveYesNo [bit],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @CreateDate datetime = GETDATE();

    INSERT INTO [dbo].[SuperPower] ([Power_name],[SuperPowerActiveYesNo], [CreateUserName], [CreateFullName], [CreateDate], [UpdateUserName], [UpdateFullName]) VALUES (@Power_name,@SuperPowerActiveYesNo, @UpdateUserName, @UpdateFullName, @CreateDate, @UpdateUserName, @UpdateFullName);

    
SET @SuperPowerId = SCOPE_IDENTITY();

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminUpdateSuperPowerById]
    @SuperPowerId [int],
@Power_name [varchar](200),
@SuperPowerActiveYesNo [bit],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @UpdateDate datetime = GETDATE();

    UPDATE [dbo].[SuperPower] SET
    [Power_name] = @Power_name,
[SuperPowerActiveYesNo] = @SuperPowerActiveYesNo,

    [UpdateUserName] = @UpdateUserName,
    [UpdateFullName] = @UpdateFullName,
    [UpdateDate] = @UpdateDate
    WHERE [SuperPowerId] = @SuperPowerId;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminDeleteSuperPowerById]
    @SuperPowerId [int],
    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DELETE FROM [dbo].[SuperPower]
    WHERE [SuperPowerId] = @SuperPowerId;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO
  


    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminInsertUserInfoById]
    @UserInfoID [int] OUTPUT,
@UserInfoUserIdentityName [nvarchar](50),
@UserInfoUserName [nvarchar](50),
@UserInfoFullName [nvarchar](50),
@UserInfoEmailAddress [nvarchar](50),
@UserInfoJobTitle [nvarchar](50),
@UserInfoActiveYesNo [bit],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @CreateDate datetime = GETDATE();

    INSERT INTO [dbo].[UserInfo] ([UserInfoUserIdentityName],[UserInfoUserName],[UserInfoFullName],[UserInfoEmailAddress],[UserInfoJobTitle],[UserInfoActiveYesNo], [CreateUserName], [CreateFullName], [CreateDate], [UpdateUserName], [UpdateFullName]) VALUES (@UserInfoUserIdentityName,@UserInfoUserName,@UserInfoFullName,@UserInfoEmailAddress,@UserInfoJobTitle,@UserInfoActiveYesNo, @UpdateUserName, @UpdateFullName, @CreateDate, @UpdateUserName, @UpdateFullName);

    
SET @UserInfoID = SCOPE_IDENTITY();

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminUpdateUserInfoById]
    @UserInfoID [int],
@UserInfoUserIdentityName [nvarchar](50),
@UserInfoUserName [nvarchar](50),
@UserInfoFullName [nvarchar](50),
@UserInfoEmailAddress [nvarchar](50),
@UserInfoJobTitle [nvarchar](50),
@UserInfoActiveYesNo [bit],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @UpdateDate datetime = GETDATE();

    UPDATE [dbo].[UserInfo] SET
    [UserInfoUserIdentityName] = @UserInfoUserIdentityName,
[UserInfoUserName] = @UserInfoUserName,
[UserInfoFullName] = @UserInfoFullName,
[UserInfoEmailAddress] = @UserInfoEmailAddress,
[UserInfoJobTitle] = @UserInfoJobTitle,
[UserInfoActiveYesNo] = @UserInfoActiveYesNo,

    [UpdateUserName] = @UpdateUserName,
    [UpdateFullName] = @UpdateFullName,
    [UpdateDate] = @UpdateDate
    WHERE [UserInfoID] = @UserInfoID;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminDeleteUserInfoById]
    @UserInfoID [int],
    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DELETE FROM [dbo].[UserInfo]
    WHERE [UserInfoID] = @UserInfoID;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO
  


    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminInsertUserInfoAccessLevelById]
    @UserInfoAccessLevelID [int] OUTPUT,
@UserInfoAccessLevelName [nvarchar](50),
@UserInfoAccessLevelNum [int],
@UserInfoAccessLevelActiveYesNo [bit],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @CreateDate datetime = GETDATE();

    INSERT INTO [dbo].[UserInfoAccessLevel] ([UserInfoAccessLevelName],[UserInfoAccessLevelNum],[UserInfoAccessLevelActiveYesNo], [CreateUserName], [CreateFullName], [CreateDate], [UpdateUserName], [UpdateFullName]) VALUES (@UserInfoAccessLevelName,@UserInfoAccessLevelNum,@UserInfoAccessLevelActiveYesNo, @UpdateUserName, @UpdateFullName, @CreateDate, @UpdateUserName, @UpdateFullName);

    
SET @UserInfoAccessLevelID = SCOPE_IDENTITY();

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminUpdateUserInfoAccessLevelById]
    @UserInfoAccessLevelID [int],
@UserInfoAccessLevelName [nvarchar](50),
@UserInfoAccessLevelNum [int],
@UserInfoAccessLevelActiveYesNo [bit],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @UpdateDate datetime = GETDATE();

    UPDATE [dbo].[UserInfoAccessLevel] SET
    [UserInfoAccessLevelName] = @UserInfoAccessLevelName,
[UserInfoAccessLevelNum] = @UserInfoAccessLevelNum,
[UserInfoAccessLevelActiveYesNo] = @UserInfoAccessLevelActiveYesNo,

    [UpdateUserName] = @UpdateUserName,
    [UpdateFullName] = @UpdateFullName,
    [UpdateDate] = @UpdateDate
    WHERE [UserInfoAccessLevelID] = @UserInfoAccessLevelID;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminDeleteUserInfoAccessLevelById]
    @UserInfoAccessLevelID [int],
    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DELETE FROM [dbo].[UserInfoAccessLevel]
    WHERE [UserInfoAccessLevelID] = @UserInfoAccessLevelID;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO
  


    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminInsertUserInfoCompanyById]
    @UserInfoCompanyID [int] OUTPUT,
@UserInfoCompanyEIN [nvarchar](50),
@UserInfoCompanyName [nvarchar](200),
@UserInfoCompanyAddress1 [nvarchar](60),
@UserInfoCompanyAddress2 [nvarchar](60),
@UserInfoCompanyCityStateZip [nvarchar](60),
@UserInfoCompanyTelephone [nvarchar](50),
@UserInfoCompanyEmailAddress [nvarchar](50),
@UserCompanyWebsiteAddress [nvarchar](50),
@UserInfoCountriesID [int],
@UserInfoCompanyActiveYesNo [bit],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @CreateDate datetime = GETDATE();

    INSERT INTO [dbo].[UserInfoCompany] ([UserInfoCompanyEIN],[UserInfoCompanyName],[UserInfoCompanyAddress1],[UserInfoCompanyAddress2],[UserInfoCompanyCityStateZip],[UserInfoCompanyTelephone],[UserInfoCompanyEmailAddress],[UserCompanyWebsiteAddress],[UserInfoCountriesID],[UserInfoCompanyActiveYesNo], [CreateUserName], [CreateFullName], [CreateDate], [UpdateUserName], [UpdateFullName]) VALUES (@UserInfoCompanyEIN,@UserInfoCompanyName,@UserInfoCompanyAddress1,@UserInfoCompanyAddress2,@UserInfoCompanyCityStateZip,@UserInfoCompanyTelephone,@UserInfoCompanyEmailAddress,@UserCompanyWebsiteAddress,@UserInfoCountriesID,@UserInfoCompanyActiveYesNo, @UpdateUserName, @UpdateFullName, @CreateDate, @UpdateUserName, @UpdateFullName);

    
SET @UserInfoCompanyID = SCOPE_IDENTITY();

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminUpdateUserInfoCompanyById]
    @UserInfoCompanyID [int],
@UserInfoCompanyEIN [nvarchar](50),
@UserInfoCompanyName [nvarchar](200),
@UserInfoCompanyAddress1 [nvarchar](60),
@UserInfoCompanyAddress2 [nvarchar](60),
@UserInfoCompanyCityStateZip [nvarchar](60),
@UserInfoCompanyTelephone [nvarchar](50),
@UserInfoCompanyEmailAddress [nvarchar](50),
@UserCompanyWebsiteAddress [nvarchar](50),
@UserInfoCountriesID [int],
@UserInfoCompanyActiveYesNo [bit],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @UpdateDate datetime = GETDATE();

    UPDATE [dbo].[UserInfoCompany] SET
    [UserInfoCompanyEIN] = @UserInfoCompanyEIN,
[UserInfoCompanyName] = @UserInfoCompanyName,
[UserInfoCompanyAddress1] = @UserInfoCompanyAddress1,
[UserInfoCompanyAddress2] = @UserInfoCompanyAddress2,
[UserInfoCompanyCityStateZip] = @UserInfoCompanyCityStateZip,
[UserInfoCompanyTelephone] = @UserInfoCompanyTelephone,
[UserInfoCompanyEmailAddress] = @UserInfoCompanyEmailAddress,
[UserCompanyWebsiteAddress] = @UserCompanyWebsiteAddress,
[UserInfoCountriesID] = @UserInfoCountriesID,
[UserInfoCompanyActiveYesNo] = @UserInfoCompanyActiveYesNo,

    [UpdateUserName] = @UpdateUserName,
    [UpdateFullName] = @UpdateFullName,
    [UpdateDate] = @UpdateDate
    WHERE [UserInfoCompanyID] = @UserInfoCompanyID;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminDeleteUserInfoCompanyById]
    @UserInfoCompanyID [int],
    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DELETE FROM [dbo].[UserInfoCompany]
    WHERE [UserInfoCompanyID] = @UserInfoCompanyID;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO
  


    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminInsertUserInfoCountriesById]
    @UserInfoCountriesID [int] OUTPUT,
@UserInfoCountriesName [nvarchar](50),
@UserInfoCountriesActiveYesNo [bit],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @CreateDate datetime = GETDATE();

    INSERT INTO [dbo].[UserInfoCountries] ([UserInfoCountriesName],[UserInfoCountriesActiveYesNo], [CreateUserName], [CreateFullName], [CreateDate], [UpdateUserName], [UpdateFullName]) VALUES (@UserInfoCountriesName,@UserInfoCountriesActiveYesNo, @UpdateUserName, @UpdateFullName, @CreateDate, @UpdateUserName, @UpdateFullName);

    
SET @UserInfoCountriesID = SCOPE_IDENTITY();

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminUpdateUserInfoCountriesById]
    @UserInfoCountriesID [int],
@UserInfoCountriesName [nvarchar](50),
@UserInfoCountriesActiveYesNo [bit],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @UpdateDate datetime = GETDATE();

    UPDATE [dbo].[UserInfoCountries] SET
    [UserInfoCountriesName] = @UserInfoCountriesName,
[UserInfoCountriesActiveYesNo] = @UserInfoCountriesActiveYesNo,

    [UpdateUserName] = @UpdateUserName,
    [UpdateFullName] = @UpdateFullName,
    [UpdateDate] = @UpdateDate
    WHERE [UserInfoCountriesID] = @UserInfoCountriesID;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminDeleteUserInfoCountriesById]
    @UserInfoCountriesID [int],
    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DELETE FROM [dbo].[UserInfoCountries]
    WHERE [UserInfoCountriesID] = @UserInfoCountriesID;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO
  


    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminInsertUserInfoStatusById]
    @UserInfoStatusID [int] OUTPUT,
@UserInfoStatusName [nvarchar](50),
@UserInfoStatusActiveYesNo [bit],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @CreateDate datetime = GETDATE();

    INSERT INTO [dbo].[UserInfoStatus] ([UserInfoStatusName],[UserInfoStatusActiveYesNo], [CreateUserName], [CreateFullName], [CreateDate], [UpdateUserName], [UpdateFullName]) VALUES (@UserInfoStatusName,@UserInfoStatusActiveYesNo, @UpdateUserName, @UpdateFullName, @CreateDate, @UpdateUserName, @UpdateFullName);

    
SET @UserInfoStatusID = SCOPE_IDENTITY();

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminUpdateUserInfoStatusById]
    @UserInfoStatusID [int],
@UserInfoStatusName [nvarchar](50),
@UserInfoStatusActiveYesNo [bit],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @UpdateDate datetime = GETDATE();

    UPDATE [dbo].[UserInfoStatus] SET
    [UserInfoStatusName] = @UserInfoStatusName,
[UserInfoStatusActiveYesNo] = @UserInfoStatusActiveYesNo,

    [UpdateUserName] = @UpdateUserName,
    [UpdateFullName] = @UpdateFullName,
    [UpdateDate] = @UpdateDate
    WHERE [UserInfoStatusID] = @UserInfoStatusID;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminDeleteUserInfoStatusById]
    @UserInfoStatusID [int],
    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DELETE FROM [dbo].[UserInfoStatus]
    WHERE [UserInfoStatusID] = @UserInfoStatusID;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO
  


    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminInsertUserInfoUserInfoAccessLevelXrefById]
    @UserInfoUserInfoAccessLevelXrefID [int] OUTPUT,
@UserInfoID [int],
@UserInfoAccessLevelID [int],
@UserInfoUserInfoAccessLevelXrefActiveYesNo [bit],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @CreateDate datetime = GETDATE();

    INSERT INTO [dbo].[UserInfoUserInfoAccessLevelXref] ([UserInfoID],[UserInfoAccessLevelID],[UserInfoUserInfoAccessLevelXrefActiveYesNo], [CreateUserName], [CreateFullName], [CreateDate], [UpdateUserName], [UpdateFullName]) VALUES (@UserInfoID,@UserInfoAccessLevelID,@UserInfoUserInfoAccessLevelXrefActiveYesNo, @UpdateUserName, @UpdateFullName, @CreateDate, @UpdateUserName, @UpdateFullName);

    
SET @UserInfoUserInfoAccessLevelXrefID = SCOPE_IDENTITY();

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminUpdateUserInfoUserInfoAccessLevelXrefById]
    @UserInfoUserInfoAccessLevelXrefID [int],
@UserInfoID [int],
@UserInfoAccessLevelID [int],
@UserInfoUserInfoAccessLevelXrefActiveYesNo [bit],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @UpdateDate datetime = GETDATE();

    UPDATE [dbo].[UserInfoUserInfoAccessLevelXref] SET
    [UserInfoID] = @UserInfoID,
[UserInfoAccessLevelID] = @UserInfoAccessLevelID,
[UserInfoUserInfoAccessLevelXrefActiveYesNo] = @UserInfoUserInfoAccessLevelXrefActiveYesNo,

    [UpdateUserName] = @UpdateUserName,
    [UpdateFullName] = @UpdateFullName,
    [UpdateDate] = @UpdateDate
    WHERE [UserInfoUserInfoAccessLevelXrefID] = @UserInfoUserInfoAccessLevelXrefID;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminDeleteUserInfoUserInfoAccessLevelXrefById]
    @UserInfoUserInfoAccessLevelXrefID [int],
    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DELETE FROM [dbo].[UserInfoUserInfoAccessLevelXref]
    WHERE [UserInfoUserInfoAccessLevelXrefID] = @UserInfoUserInfoAccessLevelXrefID;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO
  


    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminInsertUserInfoUserInfoCompanyXrefById]
    @UserInfoUserInfoCompanyXrefID [int] OUTPUT,
@UserInfoID [int],
@UserInfoCompanyID [int],
@UserInfoUserInfoCompanyXrefEmailAddressActiveYesNo [bit],
@UserInfoUserInfoCompanyXrefActiveYesNo [bit],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @CreateDate datetime = GETDATE();

    INSERT INTO [dbo].[UserInfoUserInfoCompanyXref] ([UserInfoID],[UserInfoCompanyID],[UserInfoUserInfoCompanyXrefEmailAddressActiveYesNo],[UserInfoUserInfoCompanyXrefActiveYesNo], [CreateUserName], [CreateFullName], [CreateDate], [UpdateUserName], [UpdateFullName]) VALUES (@UserInfoID,@UserInfoCompanyID,@UserInfoUserInfoCompanyXrefEmailAddressActiveYesNo,@UserInfoUserInfoCompanyXrefActiveYesNo, @UpdateUserName, @UpdateFullName, @CreateDate, @UpdateUserName, @UpdateFullName);

    
SET @UserInfoUserInfoCompanyXrefID = SCOPE_IDENTITY();

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminUpdateUserInfoUserInfoCompanyXrefById]
    @UserInfoUserInfoCompanyXrefID [int],
@UserInfoID [int],
@UserInfoCompanyID [int],
@UserInfoUserInfoCompanyXrefEmailAddressActiveYesNo [bit],
@UserInfoUserInfoCompanyXrefActiveYesNo [bit],

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @UpdateDate datetime = GETDATE();

    UPDATE [dbo].[UserInfoUserInfoCompanyXref] SET
    [UserInfoID] = @UserInfoID,
[UserInfoCompanyID] = @UserInfoCompanyID,
[UserInfoUserInfoCompanyXrefEmailAddressActiveYesNo] = @UserInfoUserInfoCompanyXrefEmailAddressActiveYesNo,
[UserInfoUserInfoCompanyXrefActiveYesNo] = @UserInfoUserInfoCompanyXrefActiveYesNo,

    [UpdateUserName] = @UpdateUserName,
    [UpdateFullName] = @UpdateFullName,
    [UpdateDate] = @UpdateDate
    WHERE [UserInfoUserInfoCompanyXrefID] = @UserInfoUserInfoCompanyXrefID;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminDeleteUserInfoUserInfoCompanyXrefById]
    @UserInfoUserInfoCompanyXrefID [int],
    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DELETE FROM [dbo].[UserInfoUserInfoCompanyXref]
    WHERE [UserInfoUserInfoCompanyXrefID] = @UserInfoUserInfoCompanyXrefID;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO
  


    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_InsertViewSuperHeroById]
    @SuperHeroId [int],
@SuperHeroUserInfoStatusID [int],
@SuperHeroUserInfoCompanyID [int],
@SuperHero_name [varchar](200),
@Full_name [varchar](200),
@Gender_id [int],
@Eye_colour_id [int],
@Hair_colour_id [int],
@Skin_colour_id [int],
@Race_id [int],
@Publisher_id [int],
@Alignment_id [int],
@Height_cm [int],
@Weight_kg [int],
@SuperHeroActiveYesNo [bit],
@GenderName [varchar](20),
@RaceName [varchar](100),
@Publisher_name [varchar](50),
@AlignmentName [varchar](10),
@EyeColourName [varchar](20),
@HairColourName [varchar](20),
@SkinColourName [varchar](20),

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;


    DECLARE @CreateDate datetime = GETDATE();

    INSERT INTO [dbo].[SuperHero] ([SuperHeroId],[SuperHeroUserInfoStatusID],[SuperHeroUserInfoCompanyID],[SuperHero_name],[Full_name],[Gender_id],[Eye_colour_id],[Hair_colour_id],[Skin_colour_id],[Race_id],[Publisher_id],[Alignment_id],[Height_cm],[Weight_kg],[SuperHeroActiveYesNo],[GenderName],[RaceName],[Publisher_name],[AlignmentName],[EyeColourName],[HairColourName],[SkinColourName], [CreateUserName], [CreateFullName], [CreateDate], [UpdateUserName], [UpdateFullName]) VALUES (@SuperHeroId,@SuperHeroUserInfoStatusID,@SuperHeroUserInfoCompanyID,@SuperHero_name,@Full_name,@Gender_id,@Eye_colour_id,@Hair_colour_id,@Skin_colour_id,@Race_id,@Publisher_id,@Alignment_id,@Height_cm,@Weight_kg,@SuperHeroActiveYesNo,@GenderName,@RaceName,@Publisher_name,@AlignmentName,@EyeColourName,@HairColourName,@SkinColourName, @UpdateUserName, @UpdateFullName, @CreateDate, @UpdateUserName, @UpdateFullName);

    

    INSERT INTO [dbo].[SuperHeroLog]
    (
    ,[LogMessage]
    ,[CreateUserName]
    ,[CreateFullName]
    ,[CreateDate]
    ,[UpdateUserName]
    ,[UpdateFullName])
    VALUES
    (
    ,'Created'
    ,@UpdateUserName
    ,@UpdateFullName
    ,@CreateDate
    ,@UpdateUserName
    ,@UpdateFullName);


    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_UpdateViewSuperHeroById]
    @SuperHeroId [int],
@SuperHeroUserInfoStatusID [int],
@SuperHeroUserInfoCompanyID [int],
@SuperHero_name [varchar](200),
@Full_name [varchar](200),
@Gender_id [int],
@Eye_colour_id [int],
@Hair_colour_id [int],
@Skin_colour_id [int],
@Race_id [int],
@Publisher_id [int],
@Alignment_id [int],
@Height_cm [int],
@Weight_kg [int],
@SuperHeroActiveYesNo [bit],
@GenderName [varchar](20),
@RaceName [varchar](100),
@Publisher_name [varchar](50),
@AlignmentName [varchar](10),
@EyeColourName [varchar](20),
@HairColourName [varchar](20),
@SkinColourName [varchar](20),

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @NoteMessage [nvarchar](2047) OUTPUT,
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @CreateDate datetime = GETDATE();

    DECLARE @StatusName [nvarchar](50) = (SELECT [UserInfoStatusName]
    FROM [dbo].[UserInfoStatus]
    WHERE [UserInfoStatusID] = @SuperHeroUserInfoStatusID);

    SET @NoteMessage = @StatusName;

    SET @SuperHeroUserInfoStatusID = IIF(@SuperHeroUserInfoStatusID = 50, 10, @SuperHeroUserInfoStatusID);

    DECLARE @UpdateDate datetime = GETDATE();

    UPDATE [dbo].[SuperHero] SET
    [SuperHeroId] = @SuperHeroId,
[SuperHeroUserInfoStatusID] = @SuperHeroUserInfoStatusID,
[SuperHeroUserInfoCompanyID] = @SuperHeroUserInfoCompanyID,
[SuperHero_name] = @SuperHero_name,
[Full_name] = @Full_name,
[Gender_id] = @Gender_id,
[Eye_colour_id] = @Eye_colour_id,
[Hair_colour_id] = @Hair_colour_id,
[Skin_colour_id] = @Skin_colour_id,
[Race_id] = @Race_id,
[Publisher_id] = @Publisher_id,
[Alignment_id] = @Alignment_id,
[Height_cm] = @Height_cm,
[Weight_kg] = @Weight_kg,
[SuperHeroActiveYesNo] = @SuperHeroActiveYesNo,
[GenderName] = @GenderName,
[RaceName] = @RaceName,
[Publisher_name] = @Publisher_name,
[AlignmentName] = @AlignmentName,
[EyeColourName] = @EyeColourName,
[HairColourName] = @HairColourName,
[SkinColourName] = @SkinColourName,

    [UpdateUserName] = @UpdateUserName,
    [UpdateFullName] = @UpdateFullName,
    [UpdateDate] = @UpdateDate
    WHERE *;

    INSERT INTO [dbo].[SuperHeroLog]
    (
    ,[LogMessage]
    ,[CreateUserName]
    ,[CreateFullName]
    ,[CreateDate]
    ,[UpdateUserName]
    ,[UpdateFullName])
    VALUES
    (
    ,@NoteMessage
    ,@UpdateUserName
    ,@UpdateFullName
    ,@CreateDate
    ,@UpdateUserName
    ,@UpdateFullName);



    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_ApproveCompeteRejectRevokeViewSuperHeroById]
    *,
    @UserInfoID [int],
    @UserInfoJobTitle [nvarchar](50),
    @SuperHeroUserInfoStatusID [int],
    @Message [varchar](2000),
    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @NoteMessage [nvarchar](2047) OUTPUT,
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @CreateDate datetime = GETDATE();

    IF @SuperHeroUserInfoStatusID = 30 Or  @SuperHeroUserInfoStatusID = 40 Or @SuperHeroUserInfoStatusID = 60 Or @SuperHeroUserInfoStatusID = 70
    BEGIN


    DECLARE @StatusName [nvarchar](50) = (SELECT [UserInfoStatusName]
    FROM [dbo].[UserInfoStatus]
    WHERE [UserInfoStatusID] = @SuperHeroUserInfoStatusID);

    SET @NoteMessage = @StatusName;

    IF @Message != ''
    BEGIN
    SET @NoteMessage = @NoteMessage + ' - ' + @Message;
    END

    IF @SuperHeroUserInfoStatusID = 30 Or @SuperHeroUserInfoStatusID = 40 Or @SuperHeroUserInfoStatusID = 70
    BEGIN

    UPDATE [dbo].[SuperHero] SET
    [SuperHeroUserInfoStatusID] = @SuperHeroUserInfoStatusID,
    [UpdateUserName] = @UpdateUserName,
    [UpdateFullName] = @UpdateFullName,
    [UpdateDate] = @CreateDate
    WHERE *;

    IF NOT EXISTS(SELECT [CreateFullName] FROM [dbo].[SuperHeroApprove] WHERE * AND [UserInfoID] = @UserInfoID)
    BEGIN

    INSERT INTO [dbo].[SuperHeroApprove]
    (
    ,[UserInfoID]
    ,[UserInfoJobTitle]
    ,[CreateUserName]
    ,[CreateFullName]
    ,[CreateDate]
    ,[UpdateUserName]
    ,[UpdateFullName])
    VALUES
    (
    ,@UserInfoID
    ,@UserInfoJobTitle
    ,@UpdateUserName
    ,@UpdateFullName
    ,@CreateDate
    ,@UpdateUserName
    ,@UpdateFullName)


    END

    END
    ELSE IF @SuperHeroUserInfoStatusID = 60
    BEGIN

    UPDATE [dbo].[SuperHero] SET
    [SuperHeroUserInfoStatusID] = 10,
    [UpdateUserName] = @UpdateUserName,
    [UpdateFullName] = @UpdateFullName,
    [UpdateDate] = @CreateDate
    WHERE *;

    DELETE FROM [dbo].[SuperHeroApprove]
    WHERE *;

    END

    INSERT INTO [dbo].[SuperHeroLog]
    (
    ,[LogMessage]
    ,[CreateUserName]
    ,[CreateFullName]
    ,[CreateDate]
    ,[UpdateUserName]
    ,[UpdateFullName])
    VALUES
    (
    ,@NoteMessage
    ,@UpdateUserName
    ,@UpdateFullName
    ,@CreateDate
    ,@UpdateUserName
    ,@UpdateFullName);



    END


    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_DeleteViewSuperHeroById]
    *,
    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DELETE FROM [dbo].[SuperHeroApprove]
    WHERE *;

    DELETE FROM [dbo].[SuperHeroLog]
    WHERE *;

    DELETE FROM [dbo].[SuperHero]
    WHERE *;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO
  


    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminInsertViewSuperHeroById]
    @SuperHeroId [int],
@SuperHeroUserInfoStatusID [int],
@SuperHeroUserInfoCompanyID [int],
@SuperHero_name [varchar](200),
@Full_name [varchar](200),
@Gender_id [int],
@Eye_colour_id [int],
@Hair_colour_id [int],
@Skin_colour_id [int],
@Race_id [int],
@Publisher_id [int],
@Alignment_id [int],
@Height_cm [int],
@Weight_kg [int],
@SuperHeroActiveYesNo [bit],
@GenderName [varchar](20),
@RaceName [varchar](100),
@Publisher_name [varchar](50),
@AlignmentName [varchar](10),
@EyeColourName [varchar](20),
@HairColourName [varchar](20),
@SkinColourName [varchar](20),

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;


    DECLARE @CreateDate datetime = GETDATE();

    INSERT INTO [dbo].[SuperHero] ([SuperHeroId],[SuperHeroUserInfoStatusID],[SuperHeroUserInfoCompanyID],[SuperHero_name],[Full_name],[Gender_id],[Eye_colour_id],[Hair_colour_id],[Skin_colour_id],[Race_id],[Publisher_id],[Alignment_id],[Height_cm],[Weight_kg],[SuperHeroActiveYesNo],[GenderName],[RaceName],[Publisher_name],[AlignmentName],[EyeColourName],[HairColourName],[SkinColourName], [CreateUserName], [CreateFullName], [CreateDate], [UpdateUserName], [UpdateFullName]) VALUES (@SuperHeroId,@SuperHeroUserInfoStatusID,@SuperHeroUserInfoCompanyID,@SuperHero_name,@Full_name,@Gender_id,@Eye_colour_id,@Hair_colour_id,@Skin_colour_id,@Race_id,@Publisher_id,@Alignment_id,@Height_cm,@Weight_kg,@SuperHeroActiveYesNo,@GenderName,@RaceName,@Publisher_name,@AlignmentName,@EyeColourName,@HairColourName,@SkinColourName, @UpdateUserName, @UpdateFullName, @CreateDate, @UpdateUserName, @UpdateFullName);

    

    INSERT INTO [dbo].[SuperHeroLog]
    (
    ,[LogMessage]
    ,[CreateUserName]
    ,[CreateFullName]
    ,[CreateDate]
    ,[UpdateUserName]
    ,[UpdateFullName])
    VALUES
    (
    ,'Created'
    ,@UpdateUserName
    ,@UpdateFullName
    ,@CreateDate
    ,@UpdateUserName
    ,@UpdateFullName);


    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminUpdateViewSuperHeroById]
    @SuperHeroId [int],
@SuperHeroUserInfoStatusID [int],
@SuperHeroUserInfoCompanyID [int],
@SuperHero_name [varchar](200),
@Full_name [varchar](200),
@Gender_id [int],
@Eye_colour_id [int],
@Hair_colour_id [int],
@Skin_colour_id [int],
@Race_id [int],
@Publisher_id [int],
@Alignment_id [int],
@Height_cm [int],
@Weight_kg [int],
@SuperHeroActiveYesNo [bit],
@GenderName [varchar](20),
@RaceName [varchar](100),
@Publisher_name [varchar](50),
@AlignmentName [varchar](10),
@EyeColourName [varchar](20),
@HairColourName [varchar](20),
@SkinColourName [varchar](20),

    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @NoteMessage [nvarchar](2047) OUTPUT,
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @CreateDate datetime = GETDATE();

    DECLARE @StatusName [nvarchar](50) = (SELECT [UserInfoStatusName]
    FROM [dbo].[UserInfoStatus]
    WHERE [UserInfoStatusID] = @SuperHeroUserInfoStatusID);

    SET @NoteMessage = @StatusName;

    SET @SuperHeroUserInfoStatusID = IIF(@SuperHeroUserInfoStatusID = 50, 10, @SuperHeroUserInfoStatusID);

    DECLARE @UpdateDate datetime = GETDATE();

    UPDATE [dbo].[SuperHero] SET
    [SuperHeroId] = @SuperHeroId,
[SuperHeroUserInfoStatusID] = @SuperHeroUserInfoStatusID,
[SuperHeroUserInfoCompanyID] = @SuperHeroUserInfoCompanyID,
[SuperHero_name] = @SuperHero_name,
[Full_name] = @Full_name,
[Gender_id] = @Gender_id,
[Eye_colour_id] = @Eye_colour_id,
[Hair_colour_id] = @Hair_colour_id,
[Skin_colour_id] = @Skin_colour_id,
[Race_id] = @Race_id,
[Publisher_id] = @Publisher_id,
[Alignment_id] = @Alignment_id,
[Height_cm] = @Height_cm,
[Weight_kg] = @Weight_kg,
[SuperHeroActiveYesNo] = @SuperHeroActiveYesNo,
[GenderName] = @GenderName,
[RaceName] = @RaceName,
[Publisher_name] = @Publisher_name,
[AlignmentName] = @AlignmentName,
[EyeColourName] = @EyeColourName,
[HairColourName] = @HairColourName,
[SkinColourName] = @SkinColourName,

    [UpdateUserName] = @UpdateUserName,
    [UpdateFullName] = @UpdateFullName,
    [UpdateDate] = @UpdateDate
    WHERE *;

    INSERT INTO [dbo].[SuperHeroLog]
    (
    ,[LogMessage]
    ,[CreateUserName]
    ,[CreateFullName]
    ,[CreateDate]
    ,[UpdateUserName]
    ,[UpdateFullName])
    VALUES
    (
    ,@NoteMessage
    ,@UpdateUserName
    ,@UpdateFullName
    ,@CreateDate
    ,@UpdateUserName
    ,@UpdateFullName);



    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminApproveCompeteRejectRevokeViewSuperHeroById]
    *,
    @UserInfoID [int],
    @UserInfoJobTitle [nvarchar](50),
    @SuperHeroUserInfoStatusID [int],
    @Message [varchar](2000),
    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @NoteMessage [nvarchar](2047) OUTPUT,
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DECLARE @CreateDate datetime = GETDATE();

    IF @SuperHeroUserInfoStatusID = 30 Or  @SuperHeroUserInfoStatusID = 40 Or @SuperHeroUserInfoStatusID = 60 Or @SuperHeroUserInfoStatusID = 70
    BEGIN


    DECLARE @StatusName [nvarchar](50) = (SELECT [UserInfoStatusName]
    FROM [dbo].[UserInfoStatus]
    WHERE [UserInfoStatusID] = @SuperHeroUserInfoStatusID);

    SET @NoteMessage = @StatusName;

    IF @Message != ''
    BEGIN
    SET @NoteMessage = @NoteMessage + ' - ' + @Message;
    END

    IF @SuperHeroUserInfoStatusID = 30 Or @SuperHeroUserInfoStatusID = 40 Or @SuperHeroUserInfoStatusID = 70
    BEGIN

    UPDATE [dbo].[SuperHero] SET
    [SuperHeroUserInfoStatusID] = @SuperHeroUserInfoStatusID,
    [UpdateUserName] = @UpdateUserName,
    [UpdateFullName] = @UpdateFullName,
    [UpdateDate] = @CreateDate
    WHERE *;

    IF NOT EXISTS(SELECT [CreateFullName] FROM [dbo].[SuperHeroApprove] WHERE * AND [UserInfoID] = @UserInfoID)
    BEGIN

    INSERT INTO [dbo].[SuperHeroApprove]
    (
    ,[UserInfoID]
    ,[UserInfoJobTitle]
    ,[CreateUserName]
    ,[CreateFullName]
    ,[CreateDate]
    ,[UpdateUserName]
    ,[UpdateFullName])
    VALUES
    (
    ,@UserInfoID
    ,@UserInfoJobTitle
    ,@UpdateUserName
    ,@UpdateFullName
    ,@CreateDate
    ,@UpdateUserName
    ,@UpdateFullName)


    END

    END
    ELSE IF @SuperHeroUserInfoStatusID = 60
    BEGIN

    UPDATE [dbo].[SuperHero] SET
    [SuperHeroUserInfoStatusID] = 10,
    [UpdateUserName] = @UpdateUserName,
    [UpdateFullName] = @UpdateFullName,
    [UpdateDate] = @CreateDate
    WHERE *;

    DELETE FROM [dbo].[SuperHeroApprove]
    WHERE *;

    END

    INSERT INTO [dbo].[SuperHeroLog]
    (
    ,[LogMessage]
    ,[CreateUserName]
    ,[CreateFullName]
    ,[CreateDate]
    ,[UpdateUserName]
    ,[UpdateFullName])
    VALUES
    (
    ,@NoteMessage
    ,@UpdateUserName
    ,@UpdateFullName
    ,@CreateDate
    ,@UpdateUserName
    ,@UpdateFullName);



    END


    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminDeleteViewSuperHeroById]
    *,
    @UpdateUserName	[nvarchar](50),
    @UpdateFullName [nvarchar](50),
    @errID  [int]       OUTPUT,
    @errText  [NVARCHAR](2047) OUTPUT

    AS
    BEGIN

    BEGIN TRY

    SET NOCOUNT ON;

    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    DELETE FROM [dbo].[SuperHeroApprove]
    WHERE *;

    DELETE FROM [dbo].[SuperHeroLog]
    WHERE *;

    DELETE FROM [dbo].[SuperHero]
    WHERE *;

    COMMIT TRANSACTION;

    END TRY

    BEGIN CATCH

    IF(@@TRANCOUNT > 0)
    ROLLBACK TRANSACTION;

    DECLARE @LogErrorMessageId [int] = ERROR_NUMBER(),
    @LogErrorMessageText [nvarchar](2047) = ERROR_MESSAGE(),
    @LogErrorSeverityLevel [int] = ERROR_SEVERITY(),
    @LogErrorState [int] = ERROR_STATE(),
    @LogErrorLineNumber [int] = ERROR_LINE(),
    @LogErrorProcedureName [nvarchar](2500) = ERROR_PROCEDURE();

    DECLARE @RC int;

    EXECUTE @RC = [dbo].[usp_LogErrorMessage] @LogErrorMessageId,
    @LogErrorMessageText,
    @LogErrorSeverityLevel,
    @LogErrorState,
    @LogErrorLineNumber,
    @LogErrorProcedureName,
    @UpdateUserName,
    @UpdateFullName;

    SET @errID =  @LogErrorMessageId;
    SET @errText = @LogErrorMessageText;


    END CATCH


    END
    GO
  



    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_GetLoadUserInfoUserInfoCompanyXrefsById]
    @UserInfoID [int]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    UUC.[UserInfoID],
    UUC.[UserInfoCompanyID],
    UC.[UserInfoCompanyName]
    FROM [dbo].[UserInfoUserInfoCompanyXref] UUC
    JOIN [dbo].[UserInfoCompany] UC ON UUC.UserInfoCompanyID = UC.UserInfoCompanyID
    WHERE  UUC.[UserInfoID] = @UserInfoID AND
    UUC.[UserInfoUserInfoCompanyXrefActiveYesNo] = 1
    ORDER BY [UserInfoCompanyName] ASC;

    END

    Go


  