--Create and use a new database
--Version of Vet Office used for 
--the Final UWP Clent Project.
--2025-07-28

USE master
GO

IF  EXISTS (SELECT name FROM sys.databases WHERE name = N'VetOfficeFP')
BEGIN
	ALTER DATABASE VetOfficeFP
	SET OFFLINE WITH ROLLBACK IMMEDIATE
	ALTER DATABASE VetOfficeFP
	SET ONLINE
	DROP DATABASE VetOfficeFP
END
GO

CREATE DATABASE VetOfficeFP
GO

USE [VetOfficeFP]
GO
/****** Object:  UserDefinedFunction [dbo].[udf_FormatPhone]    Script Date: 8/8/2024 7:01:35 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER FUNCTION [dbo].[udf_FormatPhone] 
(@phone VARCHAR(10))
RETURNS VARCHAR(14)
AS
BEGIN
	
	RETURN '(' + SUBSTRING(@phone,1,3) + ') ' + SUBSTRING(@phone,4,3) + '-' + SUBSTRING(@phone,7,4)
END
GO
/****** Object:  UserDefinedFunction [dbo].[udf_OwnerCount]    Script Date: 8/8/2024 7:01:35 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER FUNCTION [dbo].[udf_OwnerCount] 
(@PetID int)
RETURNS int
AS
BEGIN
DECLARE @OwnerCount INT
	SELECT   @OwnerCount = COUNT(*)
	FROM     OWNERSHIP 
	WHERE	PetID=@PetID
	RETURN ISNULL(@OwnerCount,0)
END
GO
/****** Object:  UserDefinedFunction [dbo].[udf_PetCount]    Script Date: 8/8/2024 7:01:35 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- 1. Scalar Function for actual Pet Count
CREATE OR ALTER FUNCTION [dbo].[udf_PetCount] 
(@ClientID int)
RETURNS int
AS
BEGIN
DECLARE @PetCount INT
	SELECT   @PetCount = COUNT(*)
	FROM     OWNERSHIP 
	WHERE	ClientID=@ClientID
	RETURN ISNULL(@PetCount,0)
END
GO
/****** Object:  Table [dbo].[CLIENT]    Script Date: 8/8/2024 7:01:35 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[CLIENT](
	[ID] [int] IDENTITY(1,1) NOT NULL,
	[FirstName] [varchar](30) NOT NULL,
	[LastName] [varchar](30) NOT NULL,
	[Phone] [char](10) NOT NULL,
	[RowVersion] [timestamp] NOT NULL,
 CONSTRAINT [PK_CLIENT] PRIMARY KEY CLUSTERED 
(
	[ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  View [dbo].[vw_Clients]    Script Date: 8/8/2024 7:01:35 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER VIEW [dbo].[vw_Clients]
AS
	SELECT   ID, FirstName, LastName, dbo.udf_FormatPhone(Phone) as Phone, [RowVersion], 
	dbo.udf_PetCount(ID) as 'How Many Pets'
	FROM      CLIENT
GO
/****** Object:  Table [dbo].[PET]    Script Date: 8/8/2024 7:01:35 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[PET](
	[ID] [int] IDENTITY(1,1) NOT NULL,
	[Tag] [char](4) NOT NULL,
	[Name] [varchar](30) NOT NULL,
	[DOB] [date] NULL,
	[SpeciesID] [int] NOT NULL,
	[Breed] [varchar](20) NULL,
	[RowVersion] [timestamp] NOT NULL,
 CONSTRAINT [pk_PET_ID] PRIMARY KEY CLUSTERED 
(
	[ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[SPECIES]    Script Date: 8/8/2024 7:01:35 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[SPECIES](
	[ID] [int] IDENTITY(1,1) NOT NULL,
	[Name] [varchar](20) NOT NULL,
 CONSTRAINT [PK_Species] PRIMARY KEY CLUSTERED 
(
	[ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  View [dbo].[vw_Pets]    Script Date: 8/8/2024 7:01:35 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER View [dbo].[vw_Pets]
As
SELECT   p.ID, p.Tag, p.Name, p.DOB, p.SpeciesID, 
	s.Name AS Species, Breed, p.RowVersion, dbo.udf_OwnerCount(p.ID) as Owners
FROM      PET AS p INNER JOIN
                SPECIES AS s ON p.SpeciesID = s.ID
GO
/****** Object:  Table [dbo].[OWNERSHIP]    Script Date: 8/8/2024 7:01:35 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[OWNERSHIP](
	[ClientID] [int] NOT NULL,
	[PetID] [int] NOT NULL,
 CONSTRAINT [PK_OWNERSHIP] PRIMARY KEY CLUSTERED 
(
	[ClientID] ASC,
	[PetID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
SET IDENTITY_INSERT [dbo].[CLIENT] ON 
GO
INSERT [dbo].[CLIENT] ([ID], [FirstName], [LastName], [Phone]) VALUES (4, N'Chukwuma', N'Rose', N'4163390042')
GO
INSERT [dbo].[CLIENT] ([ID], [FirstName], [LastName], [Phone]) VALUES (5, N'Donald', N'Ducky', N'9055551212')
GO
INSERT [dbo].[CLIENT] ([ID], [FirstName], [LastName], [Phone]) VALUES (2, N'Eve', N'MacCallum', N'6168837221')
GO
INSERT [dbo].[CLIENT] ([ID], [FirstName], [LastName], [Phone]) VALUES (1, N'Markus', N'Aleppo', N'4168709876')
GO
INSERT [dbo].[CLIENT] ([ID], [FirstName], [LastName], [Phone]) VALUES (3, N'Serena', N'Meijer', N'9059335660')
GO
SET IDENTITY_INSERT [dbo].[CLIENT] OFF
GO
INSERT [dbo].[OWNERSHIP] ([ClientID], [PetID]) VALUES (1, 1)
GO
INSERT [dbo].[OWNERSHIP] ([ClientID], [PetID]) VALUES (2, 2)
GO
INSERT [dbo].[OWNERSHIP] ([ClientID], [PetID]) VALUES (3, 3)
GO
INSERT [dbo].[OWNERSHIP] ([ClientID], [PetID]) VALUES (3, 4)
GO
INSERT [dbo].[OWNERSHIP] ([ClientID], [PetID]) VALUES (4, 5)
GO
INSERT [dbo].[OWNERSHIP] ([ClientID], [PetID]) VALUES (2, 4)
GO
SET IDENTITY_INSERT [dbo].[PET] ON 
GO
INSERT [dbo].[PET] ([ID], [Tag], [Name], [DOB], [SpeciesID], [Breed]) VALUES (1, N'CR16', N'Poppy', CAST(N'2016-11-19' AS Date), 2, N'Ragdoll')
GO
INSERT [dbo].[PET] ([ID], [Tag], [Name], [DOB], [SpeciesID], [Breed]) VALUES (2, N'CS18', N'Honey', CAST(N'2018-02-14' AS Date), 2, N'Siamese')
GO
INSERT [dbo].[PET] ([ID], [Tag], [Name], [DOB], [SpeciesID], [Breed]) VALUES (3, N'DB13', N'Frank', CAST(N'2013-05-10' AS Date), 3, N'Beagle')
GO
INSERT [dbo].[PET] ([ID], [Tag], [Name], [DOB], [SpeciesID], [Breed]) VALUES (4, N'DD09', N'Spot', CAST(N'2019-03-04' AS Date), 3, N'Dalmatian')
GO
INSERT [dbo].[PET] ([ID], [Tag], [Name], [DOB], [SpeciesID], [Breed]) VALUES (5, N'DP17', N'Bowser', CAST(N'2017-08-12' AS Date), 3, N'Pitbull')
GO
INSERT [dbo].[PET] ([ID], [Tag], [Name], [DOB], [SpeciesID], [Breed]) VALUES (6, N'DS01', N'Bozo', CAST(N'2022-02-02' AS Date), 1, N'Budgie')
GO
SET IDENTITY_INSERT [dbo].[PET] OFF
GO
SET IDENTITY_INSERT [dbo].[SPECIES] ON 
GO
INSERT [dbo].[SPECIES] ([ID], [Name]) VALUES (1, N'Bird')
GO
INSERT [dbo].[SPECIES] ([ID], [Name]) VALUES (2, N'Cat')
GO
INSERT [dbo].[SPECIES] ([ID], [Name]) VALUES (3, N'Dog')
GO
INSERT [dbo].[SPECIES] ([ID], [Name]) VALUES (4, N'Fish')
GO
INSERT [dbo].[SPECIES] ([ID], [Name]) VALUES (5, N'Horse')
GO
INSERT [dbo].[SPECIES] ([ID], [Name]) VALUES (6, N'Insect')
GO
SET IDENTITY_INSERT [dbo].[SPECIES] OFF
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_CLIENT]    Script Date: 8/8/2024 7:01:36 PM ******/
CREATE UNIQUE NONCLUSTERED INDEX [IX_CLIENT] ON [dbo].[CLIENT]
(
	[FirstName] ASC,
	[LastName] ASC,
	[Phone] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_PET_TAG]    Script Date: 8/8/2024 7:01:36 PM ******/
CREATE UNIQUE NONCLUSTERED INDEX [IX_PET_TAG] ON [dbo].[PET]
(
	[Tag] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
/****** Object:  Index [IX_Species_Name]    Script Date: 8/8/2024 7:01:36 PM ******/
CREATE UNIQUE NONCLUSTERED INDEX [IX_Species_Name] ON [dbo].[SPECIES]
(
	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
ALTER TABLE [dbo].[OWNERSHIP]  WITH CHECK ADD  CONSTRAINT [FK_OWNER_CLIENT] FOREIGN KEY([ClientID])
REFERENCES [dbo].[CLIENT] ([ID])
GO
ALTER TABLE [dbo].[OWNERSHIP] CHECK CONSTRAINT [FK_OWNER_CLIENT]
GO
ALTER TABLE [dbo].[OWNERSHIP]  WITH CHECK ADD  CONSTRAINT [FK_OWNER_PET] FOREIGN KEY([PetID])
REFERENCES [dbo].[PET] ([ID])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[OWNERSHIP] CHECK CONSTRAINT [FK_OWNER_PET]
GO
ALTER TABLE [dbo].[PET]  WITH CHECK ADD  CONSTRAINT [FK_PET_SPECIES] FOREIGN KEY([SpeciesID])
REFERENCES [dbo].[SPECIES] ([ID])
GO
ALTER TABLE [dbo].[PET] CHECK CONSTRAINT [FK_PET_SPECIES]
GO
/****** Object:  StoredProcedure [dbo].[usp_DeletePet]    Script Date: 8/8/2024 7:01:36 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

--DELETE PROCEDURE
CREATE OR ALTER PROCEDURE [dbo].[usp_DeletePet]
	@ID int
AS
BEGIN
	SET NOCOUNT OFF
	DELETE FROM PET
	WHERE ID = @ID
END
GO
/****** Object:  StoredProcedure [dbo].[usp_InsertPet]    Script Date: 8/8/2024 7:01:36 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

--Insert PROCEDURE
CREATE OR ALTER PROCEDURE [dbo].[usp_InsertPet]
	 @Tag char(4),
     @Name varchar(30),
     @DOB date,
     @SpeciesID int,
     @Breed varchar(20),
	 @ID int OUTPUT --to output the new primary key value
AS
BEGIN
	SET NOCOUNT OFF
	INSERT INTO PET
           (Tag
           ,Name
           ,DOB
           ,SpeciesID,
		   Breed)
     VALUES
           (@Tag,
            @Name,
            @DOB,
            @SpeciesID,
			@Breed)
	SELECT @ID = SCOPE_IDENTITY() WHERE @@ROWCOUNT=1 --the new PK
END
GO
/****** Object:  StoredProcedure [dbo].[usp_PetSelectBySpecies]    Script Date: 8/8/2024 7:01:36 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER Procedure [dbo].[usp_PetSelectBySpecies]
	@SpeciesID NVARCHAR(12) = NULL
AS
Begin
	SET NOCOUNT ON;

	--Handle NULL Foreign Key
	IF (@SpeciesID = '' or @SpeciesID is null) SET @SpeciesID = '0'
	DECLARE @SpeciesFK INT = CAST(@SpeciesID AS int)

	SELECT   ID, Tag, Name, DOB, SpeciesID, Species, Breed, [RowVersion], Owners
	FROM      vw_Pets
	WHERE   (SpeciesID = @SpeciesFK OR @SpeciesFK=0)
End
GO
/****** Object:  StoredProcedure [dbo].[usp_PetSelectByX]    Script Date: 8/8/2024 7:01:36 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE OR ALTER PROCEDURE [dbo].[usp_PetSelectByX]
	@SpeciesID NVARCHAR(12) = NULL,
	@Name varchar(30) = NULL,
	@DobMin VARCHAR(10) = NULL,
	@DobMax VARCHAR(10) = NULL,
	@Owners varchar(10) = NULL --Our FLAG value will be an empty string
AS
BEGIN
	SET NOCOUNT ON

	--Handle NULL text Owner Count string
	SET @Owners = ISNULL(@Owners,'')
	--Handle NULL Foreign Key
	IF (@SpeciesID = '' or @SpeciesID is null) SET @SpeciesID = '0'
	DECLARE @SpeciesFK INT = CAST(@SpeciesID AS int)
	--Handle NULL text type search string
	SET @Name = ISNULL(@Name,'')
	--SET DATE RANGE
	IF (@DobMin = '' OR @DobMin is null) SET @DobMin = '0001-01-01'
	IF (@DobMax = '' OR @DobMax is null) SET @DobMax = '9999-12-31'
	--CHECK ORDER
	IF(@DobMin > @DobMAX) 
	BEGIN --SWAP VALUES
		DECLARE @tempDate VARCHAR(10) = @DobMax
		SET @DobMax = @DobMin
		SET @DobMin = @tempDate
	END
	DECLARE @minDate DATE = CAST(@DobMin AS datetime2)
	DECLARE @maxDate DATE = CAST(@DobMax AS datetime2)
	

	SELECT  ID, Tag, Name, DOB, SpeciesID, Species, Breed, [RowVersion], Owners
	FROM      vw_Pets
	WHERE	(SpeciesID = @SpeciesFK OR @SpeciesFK = 0)
		AND (CAST(Owners AS VARCHAR(10)) = @Owners OR @Owners='')
		AND (Name LIKE '%' + @Name + '%' )
		AND (DOB Between @minDate and @maxDate)
END
GO
/****** Object:  StoredProcedure [dbo].[usp_SelectAllPets]    Script Date: 8/8/2024 7:01:36 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

--Standard Stored Procedures
--SelectAll PROCEDURE
CREATE OR ALTER PROCEDURE [dbo].[usp_SelectAllPets]
AS
BEGIN
	SET NOCOUNT ON
	SELECT   ID, Tag, Name, DOB, SpeciesID, Species, Breed, [RowVersion], Owners
	FROM      vw_Pets 
END
GO
/****** Object:  StoredProcedure [dbo].[usp_SelectPetByID]    Script Date: 8/8/2024 7:01:36 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

--SelectAll PROCEDURE
CREATE OR ALTER PROCEDURE [dbo].[usp_SelectPetByID]
	@ID int
AS
BEGIN
	SET NOCOUNT ON
	SELECT  ID, Tag, Name, DOB, SpeciesID, Species, Breed, [RowVersion], Owners
	FROM      vw_Pets
	WHERE	ID=@ID
END
GO
/****** Object:  StoredProcedure [dbo].[usp_SpeciesList]    Script Date: 8/8/2024 7:01:36 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
--List style procedures for Species Lookup
CREATE OR ALTER PROCEDURE [dbo].[usp_SpeciesList] 
AS
BEGIN
	SET NOCOUNT ON
	SELECT ID, Name AS DisplayText
	FROM Species
	ORDER BY DisplayText
END
GO
/****** Object:  StoredProcedure [dbo].[usp_UpdatePet]    Script Date: 8/8/2024 7:01:36 PM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

--UPDATE PREOCEDURE
CREATE OR ALTER PROCEDURE [dbo].[usp_UpdatePet]
	@ID int,
	@Tag char(4),
    @Name varchar(30),
    @DOB date,
    @SpeciesID int,
	@Breed	varchar(20),
	@RowVersion timestamp
AS
BEGIN
	SET NOCOUNT OFF
	UPDATE PET
    SET Tag = @Tag,
		Name = @Name,
		DOB = @DOB,
		SpeciesID = @SpeciesID,
		Breed = @Breed
	WHERE ID  = @ID AND RowVersion=@RowVersion
END
GO
USE [master]
GO
ALTER DATABASE [VetOfficeFP] SET  READ_WRITE 
GO

USE [VetOfficeFP]
GO