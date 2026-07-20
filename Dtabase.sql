USE [C:\USERS\MAKA FRANÇOIS\DOCUMENTS\HOSPITALBD.MDF]
GO

/****** Object: Table [dbo].[Docteurs] Script Date: 20/07/2026 21:44:24 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[Docteurs] (
    [CodeDoc]           INT           IDENTITY (1000, 1) NOT NULL,
    [NomDoc]            VARCHAR (50)  NOT NULL,
    [Date_NaissDoc]     DATE          NOT NULL,
    [TelephoneDoc]      INT           NOT NULL,
    [SpecialisationDoc] VARCHAR (50)  NOT NULL,
    [Mot_De_PassDoc]    NVARCHAR (50) NOT NULL
);


USE [C:\USERS\MAKA FRANÇOIS\DOCUMENTS\HOSPITALBD.MDF]
GO

/****** Object: Table [dbo].[Laboratoires] Script Date: 20/07/2026 21:49:29 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[Laboratoires] (
    [CodLab]   INT          IDENTITY (1000, 1) NOT NULL,
    [NomLab]   VARCHAR (50) NOT NULL,
    [PrixLab]  FLOAT (53)   NOT NULL,
    [TesteLab] VARCHAR (50) NOT NULL
);


USE [C:\USERS\MAKA FRANÇOIS\DOCUMENTS\HOSPITALBD.MDF]
GO

/****** Object: Table [dbo].[Patients] Script Date: 20/07/2026 21:49:55 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[Patients] (
    [CodPat]        INT          IDENTITY (1000, 1) NOT NULL,
    [NomPat]        VARCHAR (50) NOT NULL,
    [Date_NaissPat] DATE         NOT NULL,
    [TelephonePat]  INT          NOT NULL,
    [AdressPat]     VARCHAR (50) NOT NULL,
    [SexPat]        VARCHAR (10) NOT NULL,
    [MaladiePat]    VARCHAR (50) NOT NULL
);


USE [C:\USERS\MAKA FRANÇOIS\DOCUMENTS\HOSPITALBD.MDF]
GO

/****** Object: Table [dbo].[Prescriptions] Script Date: 20/07/2026 21:50:11 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[Prescriptions] (
    [CodePresc] INT IDENTITY (1000, 1) NOT NULL,
    [Patient]   INT NOT NULL,
    [Docteur]   INT NOT NULL,
    [Teste]     INT NOT NULL
);


USE [C:\USERS\MAKA FRANÇOIS\DOCUMENTS\HOSPITALBD.MDF]
GO

/****** Object: Table [dbo].[Receptionistes] Script Date: 20/07/2026 21:50:27 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[Receptionistes] (
    [CodeRec]        INT          IDENTITY (1000, 1) NOT NULL,
    [NomRec]         VARCHAR (50) NOT NULL,
    [Date_NaissRec]  DATE         NOT NULL,
    [TelephoneRec]   INT          NOT NULL,
    [Mot_De_PassRec] VARCHAR (50) NOT NULL,
    [SexeRec]        VARCHAR (10) NOT NULL
);


