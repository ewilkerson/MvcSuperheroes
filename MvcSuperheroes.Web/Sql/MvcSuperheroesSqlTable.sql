
    USE [SuperheroesDb]
    GO

    SET ANSI_NULLS ON
    GO

    SET QUOTED_IDENTIFIER ON
    GO

    
    ALTER TABLE [dbo].[Alignment] DROP CONSTRAINT [DF_Alignment_UpdateDate]
    GO

    /****** Object:  Table [dbo].[Alignment]    Script Date: 12/18/2026 4:42:51 PM ******/
    IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Alignment]') AND type in (N'U'))
    DROP TABLE [dbo].[Alignment]
    GO

    /****** Object:  Table [dbo].[Alignment]    Script Date: 12/18/2026 4:42:51 PM ******/
    SET ANSI_NULLS ON
    GO

    SET QUOTED_IDENTIFIER ON
    GO

    CREATE TABLE [dbo].[Alignment](
    [AlignmentId] [int] IDENTITY(1, 1) NOT NULL,
[AlignmentName] [varchar](10) NOT NULL,
[AlignmentActiveYesNo] [bit] NOT NULL,

    [CreateUserName] [nvarchar](50) NULL,
    [CreateFullName] [nvarchar](50) NULL,
    [CreateDate] [datetime] NOT NULL,
    [UpdateUserName] [nvarchar](50) NULL,
    [UpdateFullName] [nvarchar](50) NULL,
    [UpdateDate] [datetime] NOT NULL,
    CONSTRAINT [PK_Alignment] PRIMARY KEY CLUSTERED
    (
    [AlignmentId] ASC
    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
    ) ON [PRIMARY]
    GO

    ALTER TABLE [dbo].[Alignment] ADD  CONSTRAINT [DF_Alignment_UpdateDate]  DEFAULT (getdate()) FOR [UpdateDate]
    GO

  


    ALTER TABLE [dbo].[Attribute] DROP CONSTRAINT [DF_Attribute_UpdateDate]
    GO

    /****** Object:  Table [dbo].[Attribute]    Script Date: 12/18/2026 4:42:51 PM ******/
    IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Attribute]') AND type in (N'U'))
    DROP TABLE [dbo].[Attribute]
    GO

    /****** Object:  Table [dbo].[Attribute]    Script Date: 12/18/2026 4:42:51 PM ******/
    SET ANSI_NULLS ON
    GO

    SET QUOTED_IDENTIFIER ON
    GO

    CREATE TABLE [dbo].[Attribute](
    [AttributeId] [int] IDENTITY(1, 1) NOT NULL,
[AttributeName] [varchar](200) NOT NULL,
[AttributeActiveYesNo] [bit] NOT NULL,

    [CreateUserName] [nvarchar](50) NULL,
    [CreateFullName] [nvarchar](50) NULL,
    [CreateDate] [datetime] NOT NULL,
    [UpdateUserName] [nvarchar](50) NULL,
    [UpdateFullName] [nvarchar](50) NULL,
    [UpdateDate] [datetime] NOT NULL,
    CONSTRAINT [PK_Attribute] PRIMARY KEY CLUSTERED
    (
    [AttributeId] ASC
    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
    ) ON [PRIMARY]
    GO

    ALTER TABLE [dbo].[Attribute] ADD  CONSTRAINT [DF_Attribute_UpdateDate]  DEFAULT (getdate()) FOR [UpdateDate]
    GO

  


    ALTER TABLE [dbo].[Colour] DROP CONSTRAINT [DF_Colour_UpdateDate]
    GO

    /****** Object:  Table [dbo].[Colour]    Script Date: 12/18/2026 4:42:51 PM ******/
    IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Colour]') AND type in (N'U'))
    DROP TABLE [dbo].[Colour]
    GO

    /****** Object:  Table [dbo].[Colour]    Script Date: 12/18/2026 4:42:51 PM ******/
    SET ANSI_NULLS ON
    GO

    SET QUOTED_IDENTIFIER ON
    GO

    CREATE TABLE [dbo].[Colour](
    [ColourId] [int] IDENTITY(1, 1) NOT NULL,
[ColourName] [varchar](20) NOT NULL,
[ColourActiveYesNo] [bit] NOT NULL,

    [CreateUserName] [nvarchar](50) NULL,
    [CreateFullName] [nvarchar](50) NULL,
    [CreateDate] [datetime] NOT NULL,
    [UpdateUserName] [nvarchar](50) NULL,
    [UpdateFullName] [nvarchar](50) NULL,
    [UpdateDate] [datetime] NOT NULL,
    CONSTRAINT [PK_Colour] PRIMARY KEY CLUSTERED
    (
    [ColourId] ASC
    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
    ) ON [PRIMARY]
    GO

    ALTER TABLE [dbo].[Colour] ADD  CONSTRAINT [DF_Colour_UpdateDate]  DEFAULT (getdate()) FOR [UpdateDate]
    GO

  


    ALTER TABLE [dbo].[Gender] DROP CONSTRAINT [DF_Gender_UpdateDate]
    GO

    /****** Object:  Table [dbo].[Gender]    Script Date: 12/18/2026 4:42:51 PM ******/
    IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Gender]') AND type in (N'U'))
    DROP TABLE [dbo].[Gender]
    GO

    /****** Object:  Table [dbo].[Gender]    Script Date: 12/18/2026 4:42:51 PM ******/
    SET ANSI_NULLS ON
    GO

    SET QUOTED_IDENTIFIER ON
    GO

    CREATE TABLE [dbo].[Gender](
    [GenderId] [int] IDENTITY(1, 1) NOT NULL,
[GenderName] [varchar](20) NOT NULL,
[GenderActiveYesNo] [bit] NOT NULL,

    [CreateUserName] [nvarchar](50) NULL,
    [CreateFullName] [nvarchar](50) NULL,
    [CreateDate] [datetime] NOT NULL,
    [UpdateUserName] [nvarchar](50) NULL,
    [UpdateFullName] [nvarchar](50) NULL,
    [UpdateDate] [datetime] NOT NULL,
    CONSTRAINT [PK_Gender] PRIMARY KEY CLUSTERED
    (
    [GenderId] ASC
    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
    ) ON [PRIMARY]
    GO

    ALTER TABLE [dbo].[Gender] ADD  CONSTRAINT [DF_Gender_UpdateDate]  DEFAULT (getdate()) FOR [UpdateDate]
    GO

  


    ALTER TABLE [dbo].[HeroAttribute] DROP CONSTRAINT [DF_HeroAttribute_UpdateDate]
    GO

    /****** Object:  Table [dbo].[HeroAttribute]    Script Date: 12/18/2026 4:42:51 PM ******/
    IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[HeroAttribute]') AND type in (N'U'))
    DROP TABLE [dbo].[HeroAttribute]
    GO

    /****** Object:  Table [dbo].[HeroAttribute]    Script Date: 12/18/2026 4:42:51 PM ******/
    SET ANSI_NULLS ON
    GO

    SET QUOTED_IDENTIFIER ON
    GO

    CREATE TABLE [dbo].[HeroAttribute](
    [HeroAttributeId] [int] IDENTITY(1, 1) NOT NULL,
[Hero_id] [int] NOT NULL,
[Attribute_id] [int] NOT NULL,
[Attribute_value] [int] NOT NULL,
[HeroAttributeActiveYesNo] [bit] NOT NULL,

    [CreateUserName] [nvarchar](50) NULL,
    [CreateFullName] [nvarchar](50) NULL,
    [CreateDate] [datetime] NOT NULL,
    [UpdateUserName] [nvarchar](50) NULL,
    [UpdateFullName] [nvarchar](50) NULL,
    [UpdateDate] [datetime] NOT NULL,
    CONSTRAINT [PK_HeroAttribute] PRIMARY KEY CLUSTERED
    (
    [HeroAttributeId] ASC
    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
    ) ON [PRIMARY]
    GO

    ALTER TABLE [dbo].[HeroAttribute] ADD  CONSTRAINT [DF_HeroAttribute_UpdateDate]  DEFAULT (getdate()) FOR [UpdateDate]
    GO

  


    ALTER TABLE [dbo].[HeroPower] DROP CONSTRAINT [DF_HeroPower_UpdateDate]
    GO

    /****** Object:  Table [dbo].[HeroPower]    Script Date: 12/18/2026 4:42:51 PM ******/
    IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[HeroPower]') AND type in (N'U'))
    DROP TABLE [dbo].[HeroPower]
    GO

    /****** Object:  Table [dbo].[HeroPower]    Script Date: 12/18/2026 4:42:51 PM ******/
    SET ANSI_NULLS ON
    GO

    SET QUOTED_IDENTIFIER ON
    GO

    CREATE TABLE [dbo].[HeroPower](
    [HeroPowerId] [int] IDENTITY(1, 1) NOT NULL,
[Hero_id] [int] NOT NULL,
[Power_id] [int] NOT NULL,
[HeroPowerActiveYesNo] [bit] NOT NULL,

    [CreateUserName] [nvarchar](50) NULL,
    [CreateFullName] [nvarchar](50) NULL,
    [CreateDate] [datetime] NOT NULL,
    [UpdateUserName] [nvarchar](50) NULL,
    [UpdateFullName] [nvarchar](50) NULL,
    [UpdateDate] [datetime] NOT NULL,
    CONSTRAINT [PK_HeroPower] PRIMARY KEY CLUSTERED
    (
    [HeroPowerId] ASC
    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
    ) ON [PRIMARY]
    GO

    ALTER TABLE [dbo].[HeroPower] ADD  CONSTRAINT [DF_HeroPower_UpdateDate]  DEFAULT (getdate()) FOR [UpdateDate]
    GO

  


    ALTER TABLE [dbo].[LoadUserInfo] DROP CONSTRAINT [DF_LoadUserInfo_UpdateDate]
    GO

    /****** Object:  Table [dbo].[LoadUserInfo]    Script Date: 12/18/2026 4:42:51 PM ******/
    IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[LoadUserInfo]') AND type in (N'U'))
    DROP TABLE [dbo].[LoadUserInfo]
    GO

    /****** Object:  Table [dbo].[LoadUserInfo]    Script Date: 12/18/2026 4:42:51 PM ******/
    SET ANSI_NULLS ON
    GO

    SET QUOTED_IDENTIFIER ON
    GO

    CREATE TABLE [dbo].[LoadUserInfo](
    [UserInfoID] [int] IDENTITY(1, 1) NOT NULL,
[UserInfoUserIdentityName] [nvarchar](50) NOT NULL,
[UserInfoUserName] [nvarchar](50) NOT NULL,
[UserInfoFullName] [nvarchar](50) NOT NULL,
[UserInfoEmailAddress] [nvarchar](50) NOT NULL,
[UserInfoJobTitle] [nvarchar](50) NOT NULL,
[UserInfoActiveYesNo] [bit] NOT NULL,
[UserInfoAccessLevelID] [int] NOT NULL,

    [CreateUserName] [nvarchar](50) NULL,
    [CreateFullName] [nvarchar](50) NULL,
    [CreateDate] [datetime] NOT NULL,
    [UpdateUserName] [nvarchar](50) NULL,
    [UpdateFullName] [nvarchar](50) NULL,
    [UpdateDate] [datetime] NOT NULL,
    CONSTRAINT [PK_LoadUserInfo] PRIMARY KEY CLUSTERED
    (
    [UserInfoID] ASC
    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
    ) ON [PRIMARY]
    GO

    ALTER TABLE [dbo].[LoadUserInfo] ADD  CONSTRAINT [DF_LoadUserInfo_UpdateDate]  DEFAULT (getdate()) FOR [UpdateDate]
    GO

  


    ALTER TABLE [dbo].[Publisher] DROP CONSTRAINT [DF_Publisher_UpdateDate]
    GO

    /****** Object:  Table [dbo].[Publisher]    Script Date: 12/18/2026 4:42:51 PM ******/
    IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Publisher]') AND type in (N'U'))
    DROP TABLE [dbo].[Publisher]
    GO

    /****** Object:  Table [dbo].[Publisher]    Script Date: 12/18/2026 4:42:51 PM ******/
    SET ANSI_NULLS ON
    GO

    SET QUOTED_IDENTIFIER ON
    GO

    CREATE TABLE [dbo].[Publisher](
    [PublisherId] [int] IDENTITY(1, 1) NOT NULL,
[Publisher_name] [varchar](50) NOT NULL,
[PublisherActiveYesNo] [bit] NOT NULL,

    [CreateUserName] [nvarchar](50) NULL,
    [CreateFullName] [nvarchar](50) NULL,
    [CreateDate] [datetime] NOT NULL,
    [UpdateUserName] [nvarchar](50) NULL,
    [UpdateFullName] [nvarchar](50) NULL,
    [UpdateDate] [datetime] NOT NULL,
    CONSTRAINT [PK_Publisher] PRIMARY KEY CLUSTERED
    (
    [PublisherId] ASC
    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
    ) ON [PRIMARY]
    GO

    ALTER TABLE [dbo].[Publisher] ADD  CONSTRAINT [DF_Publisher_UpdateDate]  DEFAULT (getdate()) FOR [UpdateDate]
    GO

  


    ALTER TABLE [dbo].[Race] DROP CONSTRAINT [DF_Race_UpdateDate]
    GO

    /****** Object:  Table [dbo].[Race]    Script Date: 12/18/2026 4:42:51 PM ******/
    IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Race]') AND type in (N'U'))
    DROP TABLE [dbo].[Race]
    GO

    /****** Object:  Table [dbo].[Race]    Script Date: 12/18/2026 4:42:51 PM ******/
    SET ANSI_NULLS ON
    GO

    SET QUOTED_IDENTIFIER ON
    GO

    CREATE TABLE [dbo].[Race](
    [RaceId] [int] IDENTITY(1, 1) NOT NULL,
[RaceName] [varchar](100) NOT NULL,
[RaceActiveYesNo] [bit] NOT NULL,

    [CreateUserName] [nvarchar](50) NULL,
    [CreateFullName] [nvarchar](50) NULL,
    [CreateDate] [datetime] NOT NULL,
    [UpdateUserName] [nvarchar](50) NULL,
    [UpdateFullName] [nvarchar](50) NULL,
    [UpdateDate] [datetime] NOT NULL,
    CONSTRAINT [PK_Race] PRIMARY KEY CLUSTERED
    (
    [RaceId] ASC
    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
    ) ON [PRIMARY]
    GO

    ALTER TABLE [dbo].[Race] ADD  CONSTRAINT [DF_Race_UpdateDate]  DEFAULT (getdate()) FOR [UpdateDate]
    GO

  


    ALTER TABLE [dbo].[SuperHero] DROP CONSTRAINT [DF_SuperHero_UpdateDate]
    GO

    /****** Object:  Table [dbo].[SuperHero]    Script Date: 12/18/2026 4:42:51 PM ******/
    IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SuperHero]') AND type in (N'U'))
    DROP TABLE [dbo].[SuperHero]
    GO

    /****** Object:  Table [dbo].[SuperHero]    Script Date: 12/18/2026 4:42:51 PM ******/
    SET ANSI_NULLS ON
    GO

    SET QUOTED_IDENTIFIER ON
    GO

    CREATE TABLE [dbo].[SuperHero](
    [SuperHeroId] [int] IDENTITY(1, 1) NOT NULL,
[SuperHeroUserInfoStatusID] [int] NOT NULL,
[SuperHeroUserInfoCompanyID] [int] NOT NULL,
[SuperHero_name] [varchar](200) NOT NULL,
[Full_name] [varchar](200) NOT NULL,
[Gender_id] [int] NOT NULL,
[Eye_colour_id] [int] NOT NULL,
[Hair_colour_id] [int] NOT NULL,
[Skin_colour_id] [int] NOT NULL,
[Race_id] [int] NOT NULL,
[Publisher_id] [int] NOT NULL,
[Alignment_id] [int] NOT NULL,
[Height_cm] [int] NOT NULL,
[Weight_kg] [int] NOT NULL,
[SuperHeroActiveYesNo] [bit] NOT NULL,

    [CreateUserName] [nvarchar](50) NULL,
    [CreateFullName] [nvarchar](50) NULL,
    [CreateDate] [datetime] NOT NULL,
    [UpdateUserName] [nvarchar](50) NULL,
    [UpdateFullName] [nvarchar](50) NULL,
    [UpdateDate] [datetime] NOT NULL,
    CONSTRAINT [PK_SuperHero] PRIMARY KEY CLUSTERED
    (
    [SuperHeroId] ASC
    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
    ) ON [PRIMARY]
    GO

    ALTER TABLE [dbo].[SuperHero] ADD  CONSTRAINT [DF_SuperHero_UpdateDate]  DEFAULT (getdate()) FOR [UpdateDate]
    GO

  


    ALTER TABLE [dbo].[SuperHeroApprove] DROP CONSTRAINT [DF_SuperHeroApprove_UpdateDate]
    GO

    /****** Object:  Table [dbo].[SuperHeroApprove]    Script Date: 12/18/2026 4:42:51 PM ******/
    IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SuperHeroApprove]') AND type in (N'U'))
    DROP TABLE [dbo].[SuperHeroApprove]
    GO

    /****** Object:  Table [dbo].[SuperHeroApprove]    Script Date: 12/18/2026 4:42:51 PM ******/
    SET ANSI_NULLS ON
    GO

    SET QUOTED_IDENTIFIER ON
    GO

    CREATE TABLE [dbo].[SuperHeroApprove](
    [SuperHeroApproveID] [int] IDENTITY(1, 1) NOT NULL,
[SuperHeroId] [int] NOT NULL,
[UserInfoID] [int] NOT NULL,
[UserInfoJobTitle] [nvarchar](50) NOT NULL,

    [CreateUserName] [nvarchar](50) NULL,
    [CreateFullName] [nvarchar](50) NULL,
    [CreateDate] [datetime] NOT NULL,
    [UpdateUserName] [nvarchar](50) NULL,
    [UpdateFullName] [nvarchar](50) NULL,
    [UpdateDate] [datetime] NOT NULL,
    CONSTRAINT [PK_SuperHeroApprove] PRIMARY KEY CLUSTERED
    (
    [SuperHeroApproveID] ASC
    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
    ) ON [PRIMARY]
    GO

    ALTER TABLE [dbo].[SuperHeroApprove] ADD  CONSTRAINT [DF_SuperHeroApprove_UpdateDate]  DEFAULT (getdate()) FOR [UpdateDate]
    GO

  


    ALTER TABLE [dbo].[SuperHeroLog] DROP CONSTRAINT [DF_SuperHeroLog_UpdateDate]
    GO

    /****** Object:  Table [dbo].[SuperHeroLog]    Script Date: 12/18/2026 4:42:51 PM ******/
    IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SuperHeroLog]') AND type in (N'U'))
    DROP TABLE [dbo].[SuperHeroLog]
    GO

    /****** Object:  Table [dbo].[SuperHeroLog]    Script Date: 12/18/2026 4:42:51 PM ******/
    SET ANSI_NULLS ON
    GO

    SET QUOTED_IDENTIFIER ON
    GO

    CREATE TABLE [dbo].[SuperHeroLog](
    [SuperHeroLogID] [int] IDENTITY(1, 1) NOT NULL,
[SuperHeroId] [int] NOT NULL,
[LogMessage] [varchar](2000) NOT NULL,

    [CreateUserName] [nvarchar](50) NULL,
    [CreateFullName] [nvarchar](50) NULL,
    [CreateDate] [datetime] NOT NULL,
    [UpdateUserName] [nvarchar](50) NULL,
    [UpdateFullName] [nvarchar](50) NULL,
    [UpdateDate] [datetime] NOT NULL,
    CONSTRAINT [PK_SuperHeroLog] PRIMARY KEY CLUSTERED
    (
    [SuperHeroLogID] ASC
    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
    ) ON [PRIMARY]
    GO

    ALTER TABLE [dbo].[SuperHeroLog] ADD  CONSTRAINT [DF_SuperHeroLog_UpdateDate]  DEFAULT (getdate()) FOR [UpdateDate]
    GO

  


    ALTER TABLE [dbo].[SuperPower] DROP CONSTRAINT [DF_SuperPower_UpdateDate]
    GO

    /****** Object:  Table [dbo].[SuperPower]    Script Date: 12/18/2026 4:42:51 PM ******/
    IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SuperPower]') AND type in (N'U'))
    DROP TABLE [dbo].[SuperPower]
    GO

    /****** Object:  Table [dbo].[SuperPower]    Script Date: 12/18/2026 4:42:51 PM ******/
    SET ANSI_NULLS ON
    GO

    SET QUOTED_IDENTIFIER ON
    GO

    CREATE TABLE [dbo].[SuperPower](
    [SuperPowerId] [int] IDENTITY(1, 1) NOT NULL,
[Power_name] [varchar](200) NOT NULL,
[SuperPowerActiveYesNo] [bit] NOT NULL,

    [CreateUserName] [nvarchar](50) NULL,
    [CreateFullName] [nvarchar](50) NULL,
    [CreateDate] [datetime] NOT NULL,
    [UpdateUserName] [nvarchar](50) NULL,
    [UpdateFullName] [nvarchar](50) NULL,
    [UpdateDate] [datetime] NOT NULL,
    CONSTRAINT [PK_SuperPower] PRIMARY KEY CLUSTERED
    (
    [SuperPowerId] ASC
    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
    ) ON [PRIMARY]
    GO

    ALTER TABLE [dbo].[SuperPower] ADD  CONSTRAINT [DF_SuperPower_UpdateDate]  DEFAULT (getdate()) FOR [UpdateDate]
    GO

  


    ALTER TABLE [dbo].[UserInfo] DROP CONSTRAINT [DF_UserInfo_UpdateDate]
    GO

    /****** Object:  Table [dbo].[UserInfo]    Script Date: 12/18/2026 4:42:51 PM ******/
    IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[UserInfo]') AND type in (N'U'))
    DROP TABLE [dbo].[UserInfo]
    GO

    /****** Object:  Table [dbo].[UserInfo]    Script Date: 12/18/2026 4:42:51 PM ******/
    SET ANSI_NULLS ON
    GO

    SET QUOTED_IDENTIFIER ON
    GO

    CREATE TABLE [dbo].[UserInfo](
    [UserInfoID] [int] IDENTITY(1, 1) NOT NULL,
[UserInfoUserIdentityName] [nvarchar](50) NOT NULL,
[UserInfoUserName] [nvarchar](50) NOT NULL,
[UserInfoFullName] [nvarchar](50) NOT NULL,
[UserInfoEmailAddress] [nvarchar](50) NOT NULL,
[UserInfoJobTitle] [nvarchar](50) NOT NULL,
[UserInfoActiveYesNo] [bit] NOT NULL,

    [CreateUserName] [nvarchar](50) NULL,
    [CreateFullName] [nvarchar](50) NULL,
    [CreateDate] [datetime] NOT NULL,
    [UpdateUserName] [nvarchar](50) NULL,
    [UpdateFullName] [nvarchar](50) NULL,
    [UpdateDate] [datetime] NOT NULL,
    CONSTRAINT [PK_UserInfo] PRIMARY KEY CLUSTERED
    (
    [UserInfoID] ASC
    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
    ) ON [PRIMARY]
    GO

    ALTER TABLE [dbo].[UserInfo] ADD  CONSTRAINT [DF_UserInfo_UpdateDate]  DEFAULT (getdate()) FOR [UpdateDate]
    GO

  


    ALTER TABLE [dbo].[UserInfoAccessLevel] DROP CONSTRAINT [DF_UserInfoAccessLevel_UpdateDate]
    GO

    /****** Object:  Table [dbo].[UserInfoAccessLevel]    Script Date: 12/18/2026 4:42:51 PM ******/
    IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[UserInfoAccessLevel]') AND type in (N'U'))
    DROP TABLE [dbo].[UserInfoAccessLevel]
    GO

    /****** Object:  Table [dbo].[UserInfoAccessLevel]    Script Date: 12/18/2026 4:42:51 PM ******/
    SET ANSI_NULLS ON
    GO

    SET QUOTED_IDENTIFIER ON
    GO

    CREATE TABLE [dbo].[UserInfoAccessLevel](
    [UserInfoAccessLevelID] [int] NOT NULL,
[UserInfoAccessLevelName] [nvarchar](50) NOT NULL,
[UserInfoAccessLevelNum] [int] NOT NULL,
[UserInfoAccessLevelActiveYesNo] [bit] NOT NULL,

    [CreateUserName] [nvarchar](50) NULL,
    [CreateFullName] [nvarchar](50) NULL,
    [CreateDate] [datetime] NOT NULL,
    [UpdateUserName] [nvarchar](50) NULL,
    [UpdateFullName] [nvarchar](50) NULL,
    [UpdateDate] [datetime] NOT NULL,
    CONSTRAINT [PK_UserInfoAccessLevel] PRIMARY KEY CLUSTERED
    (
    [UserInfoAccessLevelID] ASC
    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
    ) ON [PRIMARY]
    GO

    ALTER TABLE [dbo].[UserInfoAccessLevel] ADD  CONSTRAINT [DF_UserInfoAccessLevel_UpdateDate]  DEFAULT (getdate()) FOR [UpdateDate]
    GO

  


    ALTER TABLE [dbo].[UserInfoCompany] DROP CONSTRAINT [DF_UserInfoCompany_UpdateDate]
    GO

    /****** Object:  Table [dbo].[UserInfoCompany]    Script Date: 12/18/2026 4:42:51 PM ******/
    IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[UserInfoCompany]') AND type in (N'U'))
    DROP TABLE [dbo].[UserInfoCompany]
    GO

    /****** Object:  Table [dbo].[UserInfoCompany]    Script Date: 12/18/2026 4:42:51 PM ******/
    SET ANSI_NULLS ON
    GO

    SET QUOTED_IDENTIFIER ON
    GO

    CREATE TABLE [dbo].[UserInfoCompany](
    [UserInfoCompanyID] [int] NOT NULL,
[UserInfoCompanyEIN] [nvarchar](50) NOT NULL,
[UserInfoCompanyName] [nvarchar](200) NOT NULL,
[UserInfoCompanyAddress1] [nvarchar](60) NOT NULL,
[UserInfoCompanyAddress2] [nvarchar](60) NOT NULL,
[UserInfoCompanyCityStateZip] [nvarchar](60) NOT NULL,
[UserInfoCompanyTelephone] [nvarchar](50) NOT NULL,
[UserInfoCompanyEmailAddress] [nvarchar](50) NOT NULL,
[UserCompanyWebsiteAddress] [nvarchar](50) NOT NULL,
[UserInfoCountriesID] [int] NULL,
[UserInfoCompanyActiveYesNo] [bit] NOT NULL,

    [CreateUserName] [nvarchar](50) NULL,
    [CreateFullName] [nvarchar](50) NULL,
    [CreateDate] [datetime] NOT NULL,
    [UpdateUserName] [nvarchar](50) NULL,
    [UpdateFullName] [nvarchar](50) NULL,
    [UpdateDate] [datetime] NOT NULL,
    CONSTRAINT [PK_UserInfoCompany] PRIMARY KEY CLUSTERED
    (
    [UserInfoCompanyID] ASC
    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
    ) ON [PRIMARY]
    GO

    ALTER TABLE [dbo].[UserInfoCompany] ADD  CONSTRAINT [DF_UserInfoCompany_UpdateDate]  DEFAULT (getdate()) FOR [UpdateDate]
    GO

  


    ALTER TABLE [dbo].[UserInfoCountries] DROP CONSTRAINT [DF_UserInfoCountries_UpdateDate]
    GO

    /****** Object:  Table [dbo].[UserInfoCountries]    Script Date: 12/18/2026 4:42:51 PM ******/
    IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[UserInfoCountries]') AND type in (N'U'))
    DROP TABLE [dbo].[UserInfoCountries]
    GO

    /****** Object:  Table [dbo].[UserInfoCountries]    Script Date: 12/18/2026 4:42:51 PM ******/
    SET ANSI_NULLS ON
    GO

    SET QUOTED_IDENTIFIER ON
    GO

    CREATE TABLE [dbo].[UserInfoCountries](
    [UserInfoCountriesID] [int] NOT NULL,
[UserInfoCountriesName] [nvarchar](50) NOT NULL,
[UserInfoCountriesActiveYesNo] [bit] NOT NULL,

    [CreateUserName] [nvarchar](50) NULL,
    [CreateFullName] [nvarchar](50) NULL,
    [CreateDate] [datetime] NOT NULL,
    [UpdateUserName] [nvarchar](50) NULL,
    [UpdateFullName] [nvarchar](50) NULL,
    [UpdateDate] [datetime] NOT NULL,
    CONSTRAINT [PK_UserInfoCountries] PRIMARY KEY CLUSTERED
    (
    [UserInfoCountriesID] ASC
    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
    ) ON [PRIMARY]
    GO

    ALTER TABLE [dbo].[UserInfoCountries] ADD  CONSTRAINT [DF_UserInfoCountries_UpdateDate]  DEFAULT (getdate()) FOR [UpdateDate]
    GO

  


    ALTER TABLE [dbo].[UserInfoStatus] DROP CONSTRAINT [DF_UserInfoStatus_UpdateDate]
    GO

    /****** Object:  Table [dbo].[UserInfoStatus]    Script Date: 12/18/2026 4:42:51 PM ******/
    IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[UserInfoStatus]') AND type in (N'U'))
    DROP TABLE [dbo].[UserInfoStatus]
    GO

    /****** Object:  Table [dbo].[UserInfoStatus]    Script Date: 12/18/2026 4:42:51 PM ******/
    SET ANSI_NULLS ON
    GO

    SET QUOTED_IDENTIFIER ON
    GO

    CREATE TABLE [dbo].[UserInfoStatus](
    [UserInfoStatusID] [int] NOT NULL,
[UserInfoStatusName] [nvarchar](50) NOT NULL,
[UserInfoStatusActiveYesNo] [bit] NOT NULL,

    [CreateUserName] [nvarchar](50) NULL,
    [CreateFullName] [nvarchar](50) NULL,
    [CreateDate] [datetime] NOT NULL,
    [UpdateUserName] [nvarchar](50) NULL,
    [UpdateFullName] [nvarchar](50) NULL,
    [UpdateDate] [datetime] NOT NULL,
    CONSTRAINT [PK_UserInfoStatus] PRIMARY KEY CLUSTERED
    (
    [UserInfoStatusID] ASC
    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
    ) ON [PRIMARY]
    GO

    ALTER TABLE [dbo].[UserInfoStatus] ADD  CONSTRAINT [DF_UserInfoStatus_UpdateDate]  DEFAULT (getdate()) FOR [UpdateDate]
    GO

  


    ALTER TABLE [dbo].[UserInfoUserInfoAccessLevelXref] DROP CONSTRAINT [DF_UserInfoUserInfoAccessLevelXref_UpdateDate]
    GO

    /****** Object:  Table [dbo].[UserInfoUserInfoAccessLevelXref]    Script Date: 12/18/2026 4:42:51 PM ******/
    IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[UserInfoUserInfoAccessLevelXref]') AND type in (N'U'))
    DROP TABLE [dbo].[UserInfoUserInfoAccessLevelXref]
    GO

    /****** Object:  Table [dbo].[UserInfoUserInfoAccessLevelXref]    Script Date: 12/18/2026 4:42:51 PM ******/
    SET ANSI_NULLS ON
    GO

    SET QUOTED_IDENTIFIER ON
    GO

    CREATE TABLE [dbo].[UserInfoUserInfoAccessLevelXref](
    [UserInfoUserInfoAccessLevelXrefID] [int] IDENTITY(1, 1) NOT NULL,
[UserInfoID] [int] NOT NULL,
[UserInfoAccessLevelID] [int] NOT NULL,
[UserInfoUserInfoAccessLevelXrefActiveYesNo] [bit] NOT NULL,

    [CreateUserName] [nvarchar](50) NULL,
    [CreateFullName] [nvarchar](50) NULL,
    [CreateDate] [datetime] NOT NULL,
    [UpdateUserName] [nvarchar](50) NULL,
    [UpdateFullName] [nvarchar](50) NULL,
    [UpdateDate] [datetime] NOT NULL,
    CONSTRAINT [PK_UserInfoUserInfoAccessLevelXref] PRIMARY KEY CLUSTERED
    (
    [UserInfoUserInfoAccessLevelXrefID] ASC
    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
    ) ON [PRIMARY]
    GO

    ALTER TABLE [dbo].[UserInfoUserInfoAccessLevelXref] ADD  CONSTRAINT [DF_UserInfoUserInfoAccessLevelXref_UpdateDate]  DEFAULT (getdate()) FOR [UpdateDate]
    GO

  


    ALTER TABLE [dbo].[UserInfoUserInfoCompanyXref] DROP CONSTRAINT [DF_UserInfoUserInfoCompanyXref_UpdateDate]
    GO

    /****** Object:  Table [dbo].[UserInfoUserInfoCompanyXref]    Script Date: 12/18/2026 4:42:51 PM ******/
    IF  EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[UserInfoUserInfoCompanyXref]') AND type in (N'U'))
    DROP TABLE [dbo].[UserInfoUserInfoCompanyXref]
    GO

    /****** Object:  Table [dbo].[UserInfoUserInfoCompanyXref]    Script Date: 12/18/2026 4:42:51 PM ******/
    SET ANSI_NULLS ON
    GO

    SET QUOTED_IDENTIFIER ON
    GO

    CREATE TABLE [dbo].[UserInfoUserInfoCompanyXref](
    [UserInfoUserInfoCompanyXrefID] [int] IDENTITY(1, 1) NOT NULL,
[UserInfoID] [int] NOT NULL,
[UserInfoCompanyID] [int] NOT NULL,
[UserInfoUserInfoCompanyXrefEmailAddressActiveYesNo] [bit] NOT NULL,
[UserInfoUserInfoCompanyXrefActiveYesNo] [bit] NOT NULL,

    [CreateUserName] [nvarchar](50) NULL,
    [CreateFullName] [nvarchar](50) NULL,
    [CreateDate] [datetime] NOT NULL,
    [UpdateUserName] [nvarchar](50) NULL,
    [UpdateFullName] [nvarchar](50) NULL,
    [UpdateDate] [datetime] NOT NULL,
    CONSTRAINT [PK_UserInfoUserInfoCompanyXref] PRIMARY KEY CLUSTERED
    (
    [UserInfoUserInfoCompanyXrefID] ASC
    )WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
    ) ON [PRIMARY]
    GO

    ALTER TABLE [dbo].[UserInfoUserInfoCompanyXref] ADD  CONSTRAINT [DF_UserInfoUserInfoCompanyXref_UpdateDate]  DEFAULT (getdate()) FOR [UpdateDate]
    GO

  



  