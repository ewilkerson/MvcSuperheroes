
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
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetAlignments]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [AlignmentId],
[AlignmentName],
[AlignmentActiveYesNo]
    FROM [dbo].[Alignment]
    ORDER BY [AlignmentId] ASC;

    END
    GO

    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetAlignmentById]
    @AlignmentId [int]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [AlignmentId],
[AlignmentName],
[AlignmentActiveYesNo]
    FROM [dbo].[Alignment]
    WHERE [AlignmentId] = @AlignmentId;

    END
    GO

  



    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetAttributes]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [AttributeId],
[AttributeName],
[AttributeActiveYesNo]
    FROM [dbo].[Attribute]
    ORDER BY [AttributeId] ASC;

    END
    GO

    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetAttributeById]
    @AttributeId [int]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [AttributeId],
[AttributeName],
[AttributeActiveYesNo]
    FROM [dbo].[Attribute]
    WHERE [AttributeId] = @AttributeId;

    END
    GO

  



    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetColours]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [ColourId],
[ColourName],
[ColourActiveYesNo]
    FROM [dbo].[Colour]
    ORDER BY [ColourId] ASC;

    END
    GO

    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetColourById]
    @ColourId [int]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [ColourId],
[ColourName],
[ColourActiveYesNo]
    FROM [dbo].[Colour]
    WHERE [ColourId] = @ColourId;

    END
    GO

  



    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetGenders]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [GenderId],
[GenderName],
[GenderActiveYesNo]
    FROM [dbo].[Gender]
    ORDER BY [GenderId] ASC;

    END
    GO

    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetGenderById]
    @GenderId [int]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [GenderId],
[GenderName],
[GenderActiveYesNo]
    FROM [dbo].[Gender]
    WHERE [GenderId] = @GenderId;

    END
    GO

  



    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetHeroAttributes]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [HeroAttributeId],
[Hero_id],
[Attribute_id],
[Attribute_value],
[HeroAttributeActiveYesNo]
    FROM [dbo].[HeroAttribute]
    ORDER BY [HeroAttributeId] ASC;

    END
    GO

    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetHeroAttributeById]
    @HeroAttributeId [int]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [HeroAttributeId],
[Hero_id],
[Attribute_id],
[Attribute_value],
[HeroAttributeActiveYesNo]
    FROM [dbo].[HeroAttribute]
    WHERE [HeroAttributeId] = @HeroAttributeId;

    END
    GO

  



    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetHeroPowers]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [HeroPowerId],
[Hero_id],
[Power_id],
[HeroPowerActiveYesNo]
    FROM [dbo].[HeroPower]
    ORDER BY [HeroPowerId] ASC;

    END
    GO

    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetHeroPowerById]
    @HeroPowerId [int]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [HeroPowerId],
[Hero_id],
[Power_id],
[HeroPowerActiveYesNo]
    FROM [dbo].[HeroPower]
    WHERE [HeroPowerId] = @HeroPowerId;

    END
    GO

  



    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetLoadUserInfos]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [UserInfoID],
[UserInfoUserIdentityName],
[UserInfoUserName],
[UserInfoFullName],
[UserInfoEmailAddress],
[UserInfoJobTitle],
[UserInfoActiveYesNo],
[UserInfoAccessLevelID]
    FROM [dbo].[LoadUserInfo]
    ORDER BY [UserInfoID] ASC;

    END
    GO

    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetLoadUserInfoById]
    @UserInfoID [int]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [UserInfoID],
[UserInfoUserIdentityName],
[UserInfoUserName],
[UserInfoFullName],
[UserInfoEmailAddress],
[UserInfoJobTitle],
[UserInfoActiveYesNo],
[UserInfoAccessLevelID]
    FROM [dbo].[LoadUserInfo]
    WHERE [UserInfoID] = @UserInfoID;

    END
    GO

  



    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetPublishers]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [PublisherId],
[Publisher_name],
[PublisherActiveYesNo]
    FROM [dbo].[Publisher]
    ORDER BY [PublisherId] ASC;

    END
    GO

    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetPublisherById]
    @PublisherId [int]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [PublisherId],
[Publisher_name],
[PublisherActiveYesNo]
    FROM [dbo].[Publisher]
    WHERE [PublisherId] = @PublisherId;

    END
    GO

  



    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetRaces]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [RaceId],
[RaceName],
[RaceActiveYesNo]
    FROM [dbo].[Race]
    ORDER BY [RaceId] ASC;

    END
    GO

    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetRaceById]
    @RaceId [int]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [RaceId],
[RaceName],
[RaceActiveYesNo]
    FROM [dbo].[Race]
    WHERE [RaceId] = @RaceId;

    END
    GO

  



    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetSuperHeros]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [SuperHeroId],
[SuperHeroUserInfoStatusID],
[SuperHeroUserInfoCompanyID],
[SuperHero_name],
[Full_name],
[Gender_id],
[Eye_colour_id],
[Hair_colour_id],
[Skin_colour_id],
[Race_id],
[Publisher_id],
[Alignment_id],
[Height_cm],
[Weight_kg],
[SuperHeroActiveYesNo]
    FROM [dbo].[SuperHero]
    ORDER BY [SuperHeroId] ASC;

    END
    GO

    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetSuperHeroById]
    @SuperHeroId [int]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [SuperHeroId],
[SuperHeroUserInfoStatusID],
[SuperHeroUserInfoCompanyID],
[SuperHero_name],
[Full_name],
[Gender_id],
[Eye_colour_id],
[Hair_colour_id],
[Skin_colour_id],
[Race_id],
[Publisher_id],
[Alignment_id],
[Height_cm],
[Weight_kg],
[SuperHeroActiveYesNo]
    FROM [dbo].[SuperHero]
    WHERE [SuperHeroId] = @SuperHeroId;

    END
    GO

  



    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetSuperHeroApproves]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [SuperHeroApproveID],
[SuperHeroId],
[UserInfoID],
[UserInfoJobTitle]
    FROM [dbo].[SuperHeroApprove]
    ORDER BY [SuperHeroApproveID] ASC;

    END
    GO

    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetSuperHeroApproveById]
    @SuperHeroApproveID [int]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [SuperHeroApproveID],
[SuperHeroId],
[UserInfoID],
[UserInfoJobTitle]
    FROM [dbo].[SuperHeroApprove]
    WHERE [SuperHeroApproveID] = @SuperHeroApproveID;

    END
    GO

  



    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetSuperHeroLogs]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [SuperHeroLogID],
[SuperHeroId],
[LogMessage]
    FROM [dbo].[SuperHeroLog]
    ORDER BY [SuperHeroLogID] ASC;

    END
    GO

    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetSuperHeroLogById]
    @SuperHeroLogID [int]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [SuperHeroLogID],
[SuperHeroId],
[LogMessage]
    FROM [dbo].[SuperHeroLog]
    WHERE [SuperHeroLogID] = @SuperHeroLogID;

    END
    GO

  



    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetSuperPowers]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [SuperPowerId],
[Power_name],
[SuperPowerActiveYesNo]
    FROM [dbo].[SuperPower]
    ORDER BY [SuperPowerId] ASC;

    END
    GO

    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetSuperPowerById]
    @SuperPowerId [int]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [SuperPowerId],
[Power_name],
[SuperPowerActiveYesNo]
    FROM [dbo].[SuperPower]
    WHERE [SuperPowerId] = @SuperPowerId;

    END
    GO

  



    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetUserInfos]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [UserInfoID],
[UserInfoUserIdentityName],
[UserInfoUserName],
[UserInfoFullName],
[UserInfoEmailAddress],
[UserInfoJobTitle],
[UserInfoActiveYesNo]
    FROM [dbo].[UserInfo]
    ORDER BY [UserInfoID] ASC;

    END
    GO

    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetUserInfoById]
    @UserInfoID [int]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [UserInfoID],
[UserInfoUserIdentityName],
[UserInfoUserName],
[UserInfoFullName],
[UserInfoEmailAddress],
[UserInfoJobTitle],
[UserInfoActiveYesNo]
    FROM [dbo].[UserInfo]
    WHERE [UserInfoID] = @UserInfoID;

    END
    GO

  



    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetUserInfoAccessLevels]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [UserInfoAccessLevelID],
[UserInfoAccessLevelName],
[UserInfoAccessLevelNum],
[UserInfoAccessLevelActiveYesNo]
    FROM [dbo].[UserInfoAccessLevel]
    ORDER BY [UserInfoAccessLevelID] ASC;

    END
    GO

    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetUserInfoAccessLevelById]
    @UserInfoAccessLevelID [int]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [UserInfoAccessLevelID],
[UserInfoAccessLevelName],
[UserInfoAccessLevelNum],
[UserInfoAccessLevelActiveYesNo]
    FROM [dbo].[UserInfoAccessLevel]
    WHERE [UserInfoAccessLevelID] = @UserInfoAccessLevelID;

    END
    GO

  



    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetUserInfoCompanys]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [UserInfoCompanyID],
[UserInfoCompanyEIN],
[UserInfoCompanyName],
[UserInfoCompanyAddress1],
[UserInfoCompanyAddress2],
[UserInfoCompanyCityStateZip],
[UserInfoCompanyTelephone],
[UserInfoCompanyEmailAddress],
[UserCompanyWebsiteAddress],
[UserInfoCountriesID],
[UserInfoCompanyActiveYesNo]
    FROM [dbo].[UserInfoCompany]
    ORDER BY [UserInfoCompanyID] ASC;

    END
    GO

    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetUserInfoCompanyById]
    @UserInfoCompanyID [int]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [UserInfoCompanyID],
[UserInfoCompanyEIN],
[UserInfoCompanyName],
[UserInfoCompanyAddress1],
[UserInfoCompanyAddress2],
[UserInfoCompanyCityStateZip],
[UserInfoCompanyTelephone],
[UserInfoCompanyEmailAddress],
[UserCompanyWebsiteAddress],
[UserInfoCountriesID],
[UserInfoCompanyActiveYesNo]
    FROM [dbo].[UserInfoCompany]
    WHERE [UserInfoCompanyID] = @UserInfoCompanyID;

    END
    GO

  



    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetUserInfoCountriess]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [UserInfoCountriesID],
[UserInfoCountriesName],
[UserInfoCountriesActiveYesNo]
    FROM [dbo].[UserInfoCountries]
    ORDER BY [UserInfoCountriesID] ASC;

    END
    GO

    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetUserInfoCountriesById]
    @UserInfoCountriesID [int]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [UserInfoCountriesID],
[UserInfoCountriesName],
[UserInfoCountriesActiveYesNo]
    FROM [dbo].[UserInfoCountries]
    WHERE [UserInfoCountriesID] = @UserInfoCountriesID;

    END
    GO

  



    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetUserInfoStatuss]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [UserInfoStatusID],
[UserInfoStatusName],
[UserInfoStatusActiveYesNo]
    FROM [dbo].[UserInfoStatus]
    ORDER BY [UserInfoStatusID] ASC;

    END
    GO

    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetUserInfoStatusById]
    @UserInfoStatusID [int]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [UserInfoStatusID],
[UserInfoStatusName],
[UserInfoStatusActiveYesNo]
    FROM [dbo].[UserInfoStatus]
    WHERE [UserInfoStatusID] = @UserInfoStatusID;

    END
    GO

  



    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetUserInfoUserInfoAccessLevelXrefs]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [UserInfoUserInfoAccessLevelXrefID],
[UserInfoID],
[UserInfoAccessLevelID],
[UserInfoUserInfoAccessLevelXrefActiveYesNo]
    FROM [dbo].[UserInfoUserInfoAccessLevelXref]
    ORDER BY [UserInfoUserInfoAccessLevelXrefID] ASC;

    END
    GO

    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetUserInfoUserInfoAccessLevelXrefById]
    @UserInfoUserInfoAccessLevelXrefID [int]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [UserInfoUserInfoAccessLevelXrefID],
[UserInfoID],
[UserInfoAccessLevelID],
[UserInfoUserInfoAccessLevelXrefActiveYesNo]
    FROM [dbo].[UserInfoUserInfoAccessLevelXref]
    WHERE [UserInfoUserInfoAccessLevelXrefID] = @UserInfoUserInfoAccessLevelXrefID;

    END
    GO

  



    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetUserInfoUserInfoCompanyXrefs]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [UserInfoUserInfoCompanyXrefID],
[UserInfoID],
[UserInfoCompanyID],
[UserInfoUserInfoCompanyXrefEmailAddressActiveYesNo],
[UserInfoUserInfoCompanyXrefActiveYesNo]
    FROM [dbo].[UserInfoUserInfoCompanyXref]
    ORDER BY [UserInfoUserInfoCompanyXrefID] ASC;

    END
    GO

    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetUserInfoUserInfoCompanyXrefById]
    @UserInfoUserInfoCompanyXrefID [int]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [UserInfoUserInfoCompanyXrefID],
[UserInfoID],
[UserInfoCompanyID],
[UserInfoUserInfoCompanyXrefEmailAddressActiveYesNo],
[UserInfoUserInfoCompanyXrefActiveYesNo]
    FROM [dbo].[UserInfoUserInfoCompanyXref]
    WHERE [UserInfoUserInfoCompanyXrefID] = @UserInfoUserInfoCompanyXrefID;

    END
    GO

  



    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_GetViewSuperHerosById]
    @UserInfoID [int]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    VSuperHero.[SuperHeroId],
VSuperHero.[SuperHeroUserInfoStatusID],
VSuperHero.[SuperHeroUserInfoCompanyID],
VSuperHero.[SuperHero_name],
VSuperHero.[Full_name],
VSuperHero.[Gender_id],
VSuperHero.[Eye_colour_id],
VSuperHero.[Hair_colour_id],
VSuperHero.[Skin_colour_id],
VSuperHero.[Race_id],
VSuperHero.[Publisher_id],
VSuperHero.[Alignment_id],
VSuperHero.[Height_cm],
VSuperHero.[Weight_kg],
VSuperHero.[SuperHeroActiveYesNo],
VSuperHero.[UserInfoCompanyName],
VSuperHero.[UserInfoStatusName],
VSuperHero.[GenderName],
VSuperHero.[RaceName],
VSuperHero.[Publisher_name],
VSuperHero.[AlignmentName],
VSuperHero.[EyeColourName],
VSuperHero.[HairColourName],
VSuperHero.[SkinColourName]
    FROM [dbo].[ViewSuperHero] VSuperHero
    JOIN [dbo].[UserInfoCompany] UC ON UC.[UserInfoCompanyID] = VSuperHero.[SuperHeroUserInfoCompanyID]
    JOIN [dbo].[UserInfoUserInfoCompanyXref] UUC ON UUC.[UserInfoCompanyID] = UC.[UserInfoCompanyID]
    WHERE [UserInfoID] = @UserInfoID
 AND [SuperHeroActiveYesNo] = 1
    ORDER BY  ASC;

    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_GetViewSuperHeroApprovesById]
    *
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    ROW_NUMBER() OVER(ORDER BY [SuperHeroApproveID] ASC) AS SuperHeroApproveID,
    ,
    [UserInfoID],
    [UserInfoJobTitle],
    [CreateFullName],
    [CreateDate]
    FROM [dbo].[SuperHeroApprove]
    WHERE *;

    END

    GO
    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_GetViewSuperHeroLogsById]
    *
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    ROW_NUMBER() OVER(ORDER BY [SuperHeroLogID] ASC) AS SuperHeroLogID,
    ,
    [LogMessage],
    [CreateFullName],
    [CreateDate]
    FROM [dbo].[SuperHeroLog]
    WHERE *;


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_GetViewSuperHeroById]
    *
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [SuperHeroId],
[SuperHeroUserInfoStatusID],
[SuperHeroUserInfoCompanyID],
[SuperHero_name],
[Full_name],
[Gender_id],
[Eye_colour_id],
[Hair_colour_id],
[Skin_colour_id],
[Race_id],
[Publisher_id],
[Alignment_id],
[Height_cm],
[Weight_kg],
[SuperHeroActiveYesNo],
[UserInfoCompanyName],
[UserInfoStatusName],
[GenderName],
[RaceName],
[Publisher_name],
[AlignmentName],
[EyeColourName],
[HairColourName],
[SkinColourName]
    FROM [dbo].[ViewSuperHero]
    WHERE *;

    END
    GO

  



    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetViewSuperHerosById]
    @UserInfoID [int]
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    VSuperHero.[SuperHeroId],
VSuperHero.[SuperHeroUserInfoStatusID],
VSuperHero.[SuperHeroUserInfoCompanyID],
VSuperHero.[SuperHero_name],
VSuperHero.[Full_name],
VSuperHero.[Gender_id],
VSuperHero.[Eye_colour_id],
VSuperHero.[Hair_colour_id],
VSuperHero.[Skin_colour_id],
VSuperHero.[Race_id],
VSuperHero.[Publisher_id],
VSuperHero.[Alignment_id],
VSuperHero.[Height_cm],
VSuperHero.[Weight_kg],
VSuperHero.[SuperHeroActiveYesNo],
VSuperHero.[UserInfoCompanyName],
VSuperHero.[UserInfoStatusName],
VSuperHero.[GenderName],
VSuperHero.[RaceName],
VSuperHero.[Publisher_name],
VSuperHero.[AlignmentName],
VSuperHero.[EyeColourName],
VSuperHero.[HairColourName],
VSuperHero.[SkinColourName]
    FROM [dbo].[ViewSuperHero] VSuperHero
    JOIN [dbo].[UserInfoCompany] UC ON UC.[UserInfoCompanyID] = VSuperHero.[SuperHeroUserInfoCompanyID]
    JOIN [dbo].[UserInfoUserInfoCompanyXref] UUC ON UUC.[UserInfoCompanyID] = UC.[UserInfoCompanyID]
    WHERE [UserInfoID] = @UserInfoID
    ORDER BY  ASC;

    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetViewSuperHeroApprovesById]
    *
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    ROW_NUMBER() OVER(ORDER BY [SuperHeroApproveID] ASC) AS SuperHeroApproveID,
    ,
    [UserInfoID],
    [UserInfoJobTitle],
    [CreateFullName],
    [CreateDate]
    FROM [dbo].[SuperHeroApprove]
    WHERE *;

    END

    GO
    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetViewSuperHeroLogsById]
    *
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    ROW_NUMBER() OVER(ORDER BY [SuperHeroLogID] ASC) AS SuperHeroLogID,
    ,
    [LogMessage],
    [CreateFullName],
    [CreateDate]
    FROM [dbo].[SuperHeroLog]
    WHERE *;


    END
    GO

    -- =============================================
    -- Author:		Earl L. Wilkerson Jr.
    -- Create date: 12/18/2026 4:42:51 PM
    -- Description:	<Description,,>
    -- =============================================
    CREATE OR ALTER PROCEDURE [dbo].[usp_AdminGetViewSuperHeroById]
    *
    AS
    BEGIN
    -- SET NOCOUNT ON added to prevent extra result sets from
    -- interfering with SELECT statements.
    SET NOCOUNT ON;

    SELECT
    [SuperHeroId],
[SuperHeroUserInfoStatusID],
[SuperHeroUserInfoCompanyID],
[SuperHero_name],
[Full_name],
[Gender_id],
[Eye_colour_id],
[Hair_colour_id],
[Skin_colour_id],
[Race_id],
[Publisher_id],
[Alignment_id],
[Height_cm],
[Weight_kg],
[SuperHeroActiveYesNo],
[UserInfoCompanyName],
[UserInfoStatusName],
[GenderName],
[RaceName],
[Publisher_name],
[AlignmentName],
[EyeColourName],
[HairColourName],
[SkinColourName]
    FROM [dbo].[ViewSuperHero]
    WHERE *;

    END
    GO

  



  