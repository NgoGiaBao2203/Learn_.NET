USE [master]
GO

/******** Object: Database [BookManagement2023DB] Script Date: 16/06/2023 10:27:19 CH ********/
CREATE DATABASE [BookManagement2023DB]
GO

USE [BookManagement2023DB]
GO

--------------------------------------------------------------------------------
-- 1. Tạo Bảng Book
--------------------------------------------------------------------------------
CREATE TABLE [dbo].[Book](
	[BookId] [int] NOT NULL,
	[BookName] [nvarchar](100) NOT NULL,
	[Description] [nvarchar](1000) NOT NULL,
	[ReleaseDate] [datetime] NOT NULL,
	[Quantity] [int] NOT NULL,
	[Price] [float] NOT NULL,
	[BookCategoryId] [int] NOT NULL,
	[Author] [nvarchar](50) NOT NULL,
	CONSTRAINT [PK_Book] PRIMARY KEY CLUSTERED 
	(
		[BookId] ASC
	)
	WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

--------------------------------------------------------------------------------
-- 2. Tạo Bảng BookCategory
--------------------------------------------------------------------------------
/******** Object: Table [dbo].[BookCategory] Script Date: 16/06/2023 10:27:20 CH ********/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[BookCategory](
	[BookCategoryId] [int] NOT NULL,
	[BookGenreType] [nvarchar](50) NOT NULL,
	[Description] [nvarchar](500) NOT NULL,
	CONSTRAINT [PK_BookCategory] PRIMARY KEY CLUSTERED 
	(
		[BookCategoryId] ASC
	)
	WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

--------------------------------------------------------------------------------
-- 3. Tạo Bảng BookManagementMember
--------------------------------------------------------------------------------
/******** Object: Table [dbo].[BookManagementMember] Script Date: 16/06/2023 10:27:20 CH ********/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[BookManagementMember](
	[MemberId] [int] NOT NULL,
	[Password] [nvarchar](50) NOT NULL,
	[Email] [nvarchar](50) NOT NULL,
	[FullName] [nvarchar](50) NOT NULL,
	[MemberRole] [int] NOT NULL,
	CONSTRAINT [PK_BookManagementMember] PRIMARY KEY CLUSTERED 
	(
		[MemberId] ASC
	)
	WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

--------------------------------------------------------------------------------
-- 4. Chèn Dữ liệu vào BookCategory
--------------------------------------------------------------------------------
INSERT [dbo].[BookCategory] ([BookCategoryId], [BookGenreType], [Description]) VALUES (1, N'Fiction', N'Fiction is any creative work, chiefly any narrative work, portraying individuals, events, or places in imagined ways.')
INSERT [dbo].[BookCategory] ([BookCategoryId], [BookGenreType], [Description]) VALUES (2, N'Science Fiction', N'Science fiction is a genre of speculative fiction, which typically deals with imaginative and futuristic concepts such as advanced science and technology, space exploration, time travel, parallel universes, and extraterrestrial life.')
INSERT [dbo].[BookCategory] ([BookCategoryId], [BookGenreType], [Description]) VALUES (3, N'Historical Fiction', N'Historical fiction is a literary genre in which the plot takes place in a setting related to the past.')
INSERT [dbo].[BookCategory] ([BookCategoryId], [BookGenreType], [Description]) VALUES (4, N'Finance', N'Finance is a field that deals with the study of investments. It includes the dynamics of assets and liabilities over time under conditions of certainty and uncertainty.')
GO

--------------------------------------------------------------------------------
-- 5. Chèn Dữ liệu vào BookManagementMember
--------------------------------------------------------------------------------
INSERT [dbo].[BookManagementMember] ([MemberId], [Password], [Email], [FullName], [MemberRole]) VALUES (1, N'Admin@123ww', N'Administrator@local', N'Administrator', 1)
INSERT [dbo].[BookManagementMember] ([MemberId], [Password], [Email], [FullName], [MemberRole]) VALUES (2, N'Staff@zxc123', N'Staff@local', N'Staff', 2)
INSERT [dbo].[BookManagementMember] ([MemberId], [Password], [Email], [FullName], [MemberRole]) VALUES (3, N'Member@qww11', N'Member1@local', N'Member 1', 3)
INSERT [dbo].[BookManagementMember] ([MemberId], [Password], [Email], [FullName], [MemberRole]) VALUES (4, N'Member@qasa', N'Member2@local', N'Member 2', 3)
GO

--------------------------------------------------------------------------------
-- 6. Chèn Dữ liệu vào Book
--------------------------------------------------------------------------------
INSERT [dbo].[Book] ([BookId], [BookName], [Description], [ReleaseDate], [Quantity], [Price], [BookCategoryId], [Author]) VALUES (1, N'The Great Gatsby', N'A story of the wealthy Jay Gatsby and his unrequited love for Daisy Buchanan.', CAST(N'1925-04-10T00:00:00.000' AS DateTime), 10, 15.99, 1, N'F. Scott Fitzgerald')
INSERT [dbo].[Book] ([BookId], [BookName], [Description], [ReleaseDate], [Quantity], [Price], [BookCategoryId], [Author]) VALUES (2, N'1984', N'A dystopian social science fiction novel.', CAST(N'1949-06-08T00:00:00.000' AS DateTime), 12, 12.50, 2, N'George Orwell')
INSERT [dbo].[Book] ([BookId], [BookName], [Description], [ReleaseDate], [Quantity], [Price], [BookCategoryId], [Author]) VALUES (3, N'The Help', N'A look at the lives of black maids in the South during the 1960s.', CAST(N'2009-02-10T00:00:00.000' AS DateTime), 8, 14.99, 3, N'Kathryn Stockett')
INSERT [dbo].[Book] ([BookId], [BookName], [Description], [ReleaseDate], [Quantity], [Price], [BookCategoryId], [Author]) VALUES (4, N'Rich Dad Poor Dad', N'A book on personal finance.', CAST(N'1997-04-01T00:00:00.000' AS DateTime), 20, 19.99, 4, N'Robert Kiyosaki')
INSERT [dbo].[Book] ([BookId], [BookName], [Description], [ReleaseDate], [Quantity], [Price], [BookCategoryId], [Author]) VALUES (5, N'The Martian', N'An astronaut is stranded on Mars.', CAST(N'2011-02-18T00:00:00.000' AS DateTime), 15, 11.99, 2, N'Andy Weir')
INSERT [dbo].[Book] ([BookId], [BookName], [Description], [ReleaseDate], [Quantity], [Price], [BookCategoryId], [Author]) VALUES (6, N'The Last Thing He Told Me', N'A thriller novel.', CAST(N'2023-03-14T00:00:00.000' AS DateTime), 21, 19.99, 3, N'Kristen Loesch')
INSERT [dbo].[Book] ([BookId], [BookName], [Description], [ReleaseDate], [Quantity], [Price], [BookCategoryId], [Author]) VALUES (7, N'Daughter of the Forest', N'A historical fantasy novel.', CAST(N'2011-12-31T00:00:00.000' AS DateTime), 5, 20.71, 3, N'Karen Kondazian')
INSERT [dbo].[Book] ([BookId], [BookName], [Description], [ReleaseDate], [Quantity], [Price], [BookCategoryId], [Author]) VALUES (8, N'Where the Crawdads Sing', N'A coming-of-age story and murder mystery.', CAST(N'2018-08-14T00:00:00.000' AS DateTime), 18, 14.99, 1, N'Delia Owens')
INSERT [dbo].[Book] ([BookId], [BookName], [Description], [ReleaseDate], [Quantity], [Price], [BookCategoryId], [Author]) VALUES (9, N'A Brief History of Time', N'A popular science book on cosmology.', CAST(N'1988-04-01T00:00:00.000' AS DateTime), 15, 12.99, 2, N'Carl Sagan')
INSERT [dbo].[Book] ([BookId], [BookName], [Description], [ReleaseDate], [Quantity], [Price], [BookCategoryId], [Author]) VALUES (10, N'The Psychology of Money', N'Timeless lessons on wealth, greed, and happiness.', CAST(N'2020-09-01T00:00:00.000' AS DateTime), 10, 45.99, 4, N'Anders Grath')
INSERT [dbo].[Book] ([BookId], [BookName], [Description], [ReleaseDate], [Quantity], [Price], [BookCategoryId], [Author]) VALUES (11, N'How to Manage Your Money', N'A guide to personal finance in the modern economy, along with an easy to follow path toward better financial stability that will give hope to even the most financially strapped households.', CAST(N'2020-10-02T00:00:00.000' AS DateTime), 19, 13.6, 4, N'N’Bola Sokunbi')
INSERT [dbo].[Book] ([BookId], [BookName], [Description], [ReleaseDate], [Quantity], [Price], [BookCategoryId], [Author]) VALUES (12, N'The Midnight Library', N'A fantasy novel about a woman who gets the chance to undo her regrets.', CAST(N'2020-08-13T00:00:00.000' AS DateTime), 17, 14.99, 1, N'Matt Haig')
INSERT [dbo].[Book] ([BookId], [BookName], [Description], [ReleaseDate], [Quantity], [Price], [BookCategoryId], [Author]) VALUES (13, N'The Silent Patient', N'A psychological thriller.', CAST(N'2019-02-26T00:00:00.000' AS DateTime), 15, 12.99, 2, N'Carl Sagan')
INSERT [dbo].[Book] ([BookId], [BookName], [Description], [ReleaseDate], [Quantity], [Price], [BookCategoryId], [Author]) VALUES (14, N'The Vanishing Half', N'A novel about twin sisters.', CAST(N'2020-06-02T00:00:00.000' AS DateTime), 16, 15.99, 1, N'Brit Bennett')
INSERT [dbo].[Book] ([BookId], [BookName], [Description], [ReleaseDate], [Quantity], [Price], [BookCategoryId], [Author]) VALUES (15, N'The Lincoln Highway', N'A novel about two brothers on a journey.', CAST(N'2021-10-05T00:00:00.000' AS DateTime), 14, 16.99, 3, N'Amor Towles')
GO

--------------------------------------------------------------------------------
-- 7. Thiết lập Khóa Ngoại cho Bảng Book
--------------------------------------------------------------------------------
ALTER TABLE [dbo].[Book]  WITH CHECK ADD  CONSTRAINT [FK_Book_BookCategory] FOREIGN KEY([BookCategoryId])
REFERENCES [dbo].[BookCategory] ([BookCategoryId])
GO

ALTER TABLE [dbo].[Book] CHECK CONSTRAINT [FK_Book_BookCategory]
GO

--------------------------------------------------------------------------------
-- 8. Thiết lập Database Read/Write
--------------------------------------------------------------------------------
USE [master]
GO

ALTER DATABASE [BookManagement2023DB] SET READ_WRITE 
GO