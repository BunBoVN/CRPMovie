USE [ComputerRazorPagesContext-d80a3cab-5907-4db6-8659-41bd8077e84d]
GO
/****** Object:  Table [dbo].[__EFMigrationsHistory]    Script Date: 5/23/2026 5:33:07 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[__EFMigrationsHistory](
	[MigrationId] [nvarchar](150) NOT NULL,
	[ProductVersion] [nvarchar](32) NOT NULL,
 CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY CLUSTERED 
(
	[MigrationId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[AspNetRoleClaims]    Script Date: 5/23/2026 5:33:07 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[AspNetRoleClaims](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[RoleId] [nvarchar](450) NOT NULL,
	[ClaimType] [nvarchar](max) NULL,
	[ClaimValue] [nvarchar](max) NULL,
 CONSTRAINT [PK_AspNetRoleClaims] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[AspNetRoles]    Script Date: 5/23/2026 5:33:07 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[AspNetRoles](
	[Id] [nvarchar](450) NOT NULL,
	[Name] [nvarchar](256) NULL,
	[NormalizedName] [nvarchar](256) NULL,
	[ConcurrencyStamp] [nvarchar](max) NULL,
 CONSTRAINT [PK_AspNetRoles] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[AspNetUserClaims]    Script Date: 5/23/2026 5:33:07 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[AspNetUserClaims](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[UserId] [nvarchar](450) NOT NULL,
	[ClaimType] [nvarchar](max) NULL,
	[ClaimValue] [nvarchar](max) NULL,
 CONSTRAINT [PK_AspNetUserClaims] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[AspNetUserLogins]    Script Date: 5/23/2026 5:33:07 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[AspNetUserLogins](
	[LoginProvider] [nvarchar](128) NOT NULL,
	[ProviderKey] [nvarchar](128) NOT NULL,
	[ProviderDisplayName] [nvarchar](max) NULL,
	[UserId] [nvarchar](450) NOT NULL,
 CONSTRAINT [PK_AspNetUserLogins] PRIMARY KEY CLUSTERED 
(
	[LoginProvider] ASC,
	[ProviderKey] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[AspNetUserRoles]    Script Date: 5/23/2026 5:33:07 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[AspNetUserRoles](
	[UserId] [nvarchar](450) NOT NULL,
	[RoleId] [nvarchar](450) NOT NULL,
 CONSTRAINT [PK_AspNetUserRoles] PRIMARY KEY CLUSTERED 
(
	[UserId] ASC,
	[RoleId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[AspNetUsers]    Script Date: 5/23/2026 5:33:07 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[AspNetUsers](
	[Id] [nvarchar](450) NOT NULL,
	[UserName] [nvarchar](256) NULL,
	[NormalizedUserName] [nvarchar](256) NULL,
	[Email] [nvarchar](256) NULL,
	[NormalizedEmail] [nvarchar](256) NULL,
	[EmailConfirmed] [bit] NOT NULL,
	[PasswordHash] [nvarchar](max) NULL,
	[SecurityStamp] [nvarchar](max) NULL,
	[ConcurrencyStamp] [nvarchar](max) NULL,
	[PhoneNumber] [nvarchar](max) NULL,
	[PhoneNumberConfirmed] [bit] NOT NULL,
	[TwoFactorEnabled] [bit] NOT NULL,
	[LockoutEnd] [datetimeoffset](7) NULL,
	[LockoutEnabled] [bit] NOT NULL,
	[AccessFailedCount] [int] NOT NULL,
 CONSTRAINT [PK_AspNetUsers] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[AspNetUserTokens]    Script Date: 5/23/2026 5:33:07 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[AspNetUserTokens](
	[UserId] [nvarchar](450) NOT NULL,
	[LoginProvider] [nvarchar](128) NOT NULL,
	[Name] [nvarchar](128) NOT NULL,
	[Value] [nvarchar](max) NULL,
 CONSTRAINT [PK_AspNetUserTokens] PRIMARY KEY CLUSTERED 
(
	[UserId] ASC,
	[LoginProvider] ASC,
	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Favorite]    Script Date: 5/23/2026 5:33:07 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Favorite](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[UserId] [nvarchar](max) NULL,
	[MovieId] [int] NOT NULL,
	[CreatedAt] [datetime2](7) NOT NULL,
 CONSTRAINT [PK_Favorite] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Movie]    Script Date: 5/23/2026 5:33:07 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Movie](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[Title] [nvarchar](450) NOT NULL,
	[Genre] [nvarchar](max) NOT NULL,
	[Country] [nvarchar](max) NULL,
	[ReleaseYear] [int] NOT NULL,
	[Duration] [nvarchar](max) NULL,
	[Description] [nvarchar](max) NULL,
	[PosterUrl] [nvarchar](max) NULL,
	[VideoUrl] [nvarchar](max) NOT NULL,
 CONSTRAINT [PK_Movie] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[Review]    Script Date: 5/23/2026 5:33:07 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Review](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[MovieId] [int] NOT NULL,
	[UserName] [nvarchar](max) NOT NULL,
	[Stars] [int] NOT NULL,
	[Content] [nvarchar](max) NOT NULL,
	[CreatedAt] [datetime2](7) NOT NULL,
	[LikesCount] [int] NOT NULL,
	[ParentReviewId] [int] NULL,
	[UserAvatar] [nvarchar](max) NOT NULL,
	[UserId] [nvarchar](450) NULL,
	[LikedByUsers] [nvarchar](max) NOT NULL,
 CONSTRAINT [PK_Review] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Object:  Table [dbo].[User]    Script Date: 5/23/2026 5:33:07 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[User](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[FullName] [nvarchar](100) NOT NULL,
	[Email] [nvarchar](150) NOT NULL,
	[PasswordHash] [nvarchar](255) NOT NULL,
	[Role] [nvarchar](20) NOT NULL,
	[CreatedAt] [datetime2](7) NOT NULL,
 CONSTRAINT [PK_User] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[WatchLog]    Script Date: 5/23/2026 5:33:07 AM ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[WatchLog](
	[Id] [int] IDENTITY(1,1) NOT NULL,
	[UserId] [nvarchar](max) NULL,
	[MovieId] [int] NOT NULL,
	[LastViewed] [datetime2](7) NOT NULL,
	[ProgressSeconds] [int] NOT NULL,
	[Status] [nvarchar](50) NULL,
 CONSTRAINT [PK_WatchLog] PRIMARY KEY CLUSTERED 
(
	[Id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
INSERT [dbo].[__EFMigrationsHistory] ([MigrationId], [ProductVersion]) VALUES (N'20260418065142_InitialCreateNew', N'8.0.23')
INSERT [dbo].[__EFMigrationsHistory] ([MigrationId], [ProductVersion]) VALUES (N'20260516092819_UpgradeReviewSystemV2', N'8.0.23')
INSERT [dbo].[__EFMigrationsHistory] ([MigrationId], [ProductVersion]) VALUES (N'20260521170303_UpgradeLikesAndAvatars', N'8.0.23')
INSERT [dbo].[__EFMigrationsHistory] ([MigrationId], [ProductVersion]) VALUES (N'20260522094046_AllowAnonymousReviews', N'8.0.23')
GO
INSERT [dbo].[AspNetRoles] ([Id], [Name], [NormalizedName], [ConcurrencyStamp]) VALUES (N'82d79ff6-2ca8-479e-8495-04c8314c81e4', N'Admin', N'ADMIN', NULL)
GO
SET IDENTITY_INSERT [dbo].[Movie] ON 

INSERT [dbo].[Movie] ([Id], [Title], [Genre], [Country], [ReleaseYear], [Duration], [Description], [PosterUrl], [VideoUrl]) VALUES (2, N'Avengers: Endgame', N'Hành động, Viễn tưởng, Tình cảm, Phiêu lưu, Kịch tính, Chiến tranh, Tâm lý', N'Mỹ', 2019, N'181 phút', N'Sau sự kiện Infinity War, một nửa sự sống trong vũ trụ bị xóa sổ bởi cú búng tay của Thanos. Các siêu anh hùng còn sống như Iron Man, Captain America, Thor, Hulk, Black Widow và Hawkeye lên kế hoạch du hành thời gian để thu thập lại các Viên đá Vô cực từ quá khứ nhằm đảo ngược thảm họa. Phim chia làm ba phần chính: nỗi đau sau thảm họa, hành trình du hành thời gian và trận chiến cuối cùng. Cao trào là trận chiến hoành tráng chống lại Thanos, với sự hy sinh của Tony Stark và kết thúc bình dị của Steve Rogers bên Peggy Carter.', N'https://th.bing.com/th/id/OIP.6VWhpHAryj6k2kSJjuhy3QHaK9?w=202&h=300&c=7&r=0&o=7&dpr=1.3&pid=1.7&rm=3', N'https://www.youtube.com/embed/8gcRTMr-rlg')
INSERT [dbo].[Movie] ([Id], [Title], [Genre], [Country], [ReleaseYear], [Duration], [Description], [PosterUrl], [VideoUrl]) VALUES (3, N'Attack On Titan (AOT)', N'Hành động, Viễn tưởng, Kinh dị, Tình cảm, Hài hước, Hoạt hình, Phiêu lưu, Kịch tính, Trinh thám, Cổ trang, Gia đình, Chiến tranh, Tâm lý, Hình sự', N'Nhật', 2020, N'181 phút', N'Attack on Titan (Shingeki no Kyojin) - Đại chiến người khổng lồ, không chỉ là một bộ anime/manga đình đám mà còn là một bản anh hùng ca dữ dội về số phận con người, chiến tranh và sự giằng xé giữa tự do và áp bức.', N'https://tse2.mm.bing.net/th/id/OIP.VkE-G4Zx2vy-FPBvp3y8qQHaLR?r=0&rs=1&pid=ImgDetMain&o=7&rm=3', N'https://www.youtube.com/embed/xPvcHmuj4oU')
INSERT [dbo].[Movie] ([Id], [Title], [Genre], [Country], [ReleaseYear], [Duration], [Description], [PosterUrl], [VideoUrl]) VALUES (4, N'The Lord of The Rings The Return of The King', N'Hành động, Viễn tưởng, Kinh dị, Tình cảm, Phiêu lưu, Cổ trang, Chiến tranh', N'Mỹ', 2003, N'181 phút', N'Các thế lực ánh sáng và bóng tối cổ xưa phân tranh thắng bại. Một thành viên của hiệp hội nhẫn sẽ là người thừa kế ngai vàng. Đạo diễn: Peter Jackson Diễn viên: Cate Blanchett, Elijah Wood, Ian Mckellen, Orlando Bloom, Sean Astin, Viggo Mortensen Thể loại: Hành động và phiêu lưu', N'https://image.tmdb.org/t/p/original/uexxR7Kw1qYbZk0RYaF9Rx5ykbj.jpg', N'https://www.youtube.com/embed/w86sDrAtq-0')
INSERT [dbo].[Movie] ([Id], [Title], [Genre], [Country], [ReleaseYear], [Duration], [Description], [PosterUrl], [VideoUrl]) VALUES (5, N'Spider-Man: No Way Home', N'Hành động, Tình cảm, Hài hước, Kịch tính, Tâm lý', N'Mỹ', 2021, N'181 phút', N'Spider-Man: Người Nhện Không Còn Nhà - Apple TV Lần đầu trong lịch sử phim Người Nhện, thân phận của anh hùng khu phố thân thiện bị hé lộ, gây nên mâu thuẫn giữa trách nhiệm siêu anh hùng với cuộc sống thường ngày và khiến những người cậu yêu thương nhất gặp nguy hiểm.', N'https://tse4.mm.bing.net/th/id/OIP.2RD_hsaJBi3p2u5jyYXGdgHaJQ?r=0&rs=1&pid=ImgDetMain&o=7&rm=3', N'https://www.youtube.com/embed/Vh1YQH_vEvc')
INSERT [dbo].[Movie] ([Id], [Title], [Genre], [Country], [ReleaseYear], [Duration], [Description], [PosterUrl], [VideoUrl]) VALUES (6, N'3 Idiots', N'Tình cảm, Hài hước, Kịch tính', N'Ấn Độ', 2009, N'181 phút', N'Phim 3 Chàng Ngốc bộ phim kể về tình bạn của ba anh chàng Farhan, Raju và Rancho từ khi họ còn là sinh viên đến khi trưởng thành. Trong thời gian ngồi trên giảng đường, Rancho đã có ảnh hưởng rất lớn đến cuộc sống, tương lai của Farhan và Raju. Sau khi ra trường, Rancho đột nhiên biến mất. 10 năm sau, khi tìm được manh mối về nơi sinh sống của cậu bạn thân năm xưa, Farhan và Raju quyết định lên đường tìm Rancho...', N'https://image.tmdb.org/t/p/original/66A9MqXOyVFCssoloscw79z8Tew.jpg', N'https://www.youtube.com/embed/e5rJ-Tdgaqc')
INSERT [dbo].[Movie] ([Id], [Title], [Genre], [Country], [ReleaseYear], [Duration], [Description], [PosterUrl], [VideoUrl]) VALUES (7, N'The Matrix (1999)', N'Hành động, Viễn tưởng, Kịch tính', N'Mỹ', 1999, N'136 phút', N'The Matrix (MaTrận) là bộ phim khoa học giả tưởng về tương lai. Trong tương lai đó, Thomas, biệt danh Neo, là một hacker luôn có cảm giác khác thường về thế giới thực. Cho tới khi người đàn ông tự xưng là Morpheus tìm đến anh.', N'https://tse1.mm.bing.net/th/id/OIP.hEWrJSlzUXiQMoa3sYqT-AHaLH?r=0&rs=1&pid=ImgDetMain&o=7&rm=3', N'https://www.youtube.com/embed/2y4YcymJWS4')
INSERT [dbo].[Movie] ([Id], [Title], [Genre], [Country], [ReleaseYear], [Duration], [Description], [PosterUrl], [VideoUrl]) VALUES (8, N'Breaking Bad', N'Hành động, Kịch tính, Trinh thám, Tâm lý, Hình sự', N'Mỹ', 2021, N'172 phút', N'"Breaking Bad" kể về câu chuyện của Walter White, một giáo viên hóa học trung học, người đã chuyển mình từ một người đàn ông hiền lành thành một ông trùm ma túy sau khi phát hiện mình mắc bệnh ung thư phổi giai đoạn cuối. Để đảm bảo tài chính cho gia đình trước khi qua đời, Walter hợp tác với cựu học sinh Jesse Pinkman để sản xuất và phân phối ma túy đá.', N'https://mir-s3-cdn-cf.behance.net/project_modules/max_1200/3a1654116269619.605e35b102e33.jpg', N'https://www.youtube.com/embed/8XVnRzr7Bd4')
INSERT [dbo].[Movie] ([Id], [Title], [Genre], [Country], [ReleaseYear], [Duration], [Description], [PosterUrl], [VideoUrl]) VALUES (9, N'Wall-E', N'Hành động, Viễn tưởng, Tình cảm, Hài hước, Hoạt hình, Phiêu lưu', N'Mỹ', 2008, N'98 phút', N'Bộ phim bắt đầu với bối cảnh Trái đất vào thế kỷ 29, một vùng đất cằn cỗi đầy ô nhiễm và các mảnh kim loại phế liệu. Để giúp dọn dẹp mớ hỗn độn này, một chú rô bốt nhỏ tên là WALL-E được giao nhiệm vụ nén một lượng lớn rác thải thành những đống nhỏ hơn.', N'https://www.themoviedb.org/t/p/original/1QK5TPUKuOehnOZVE874G51g4d3.jpg', N'https://www.youtube.com/embed/EvObDHIc5M8')
INSERT [dbo].[Movie] ([Id], [Title], [Genre], [Country], [ReleaseYear], [Duration], [Description], [PosterUrl], [VideoUrl]) VALUES (10, N'Squid Game', N'Hành động, Kinh dị, Kịch tính, Trinh thám, Tâm lý, Hình sự', N'Hàn', 2021, N'200 phút', N'Bộ phim kể về Seong Gi-hun, một người đàn ông trung niên đang gặp khó khăn tài chính và bị cuốn vào một trò chơi sinh tồn bí ẩn cùng với 455 người khác. Họ tham gia vào sáu trò chơi dựa trên các trò chơi dân gian Hàn Quốc, nhưng với luật chơi tàn nhẫn: người thua sẽ phải trả giá bằng mạng sống. Giải thưởng cho người chiến thắng là 45,6 tỷ Won, một số tiền đủ lớn để thay đổi cuộc đời họ.', N'https://images-wixmp-ed30a86b8c4ca887773594c2.wixmp.com/f/5a7382a8-7e17-48bb-9295-77dc9a4f446f/desjcxr-c24df005-bdff-4fe2-82bb-24fcf40f6b70.jpg/v1/fill/w_720,h_1110,q_70,strp/squid_game___poster_by_rosereystock_desjcxr-pre.jpg?token=eyJ0eXAiOiJKV1QiLCJhbGciOiJIUzI1NiJ9.eyJzdWIiOiJ1cm46YXBwOjdlMGQxODg5ODIyNjQzNzNhNWYwZDQxNWVhMGQyNmUwIiwiaXNzIjoidXJuOmFwcDo3ZTBkMTg4OTgyMjY0MzczYTVmMGQ0MTVlYTBkMjZlMCIsIm9iaiI6W1t7ImhlaWdodCI6Ijw9MTk3NCIsInBhdGgiOiJcL2ZcLzVhNzM4MmE4LTdlMTctNDhiYi05Mjk1LTc3ZGM5YTRmNDQ2ZlwvZGVzamN4ci1jMjRkZjAwNS1iZGZmLTRmZTItODJiYi0yNGZjZjQwZjZiNzAuanBnIiwid2lkdGgiOiI8PTEyODAifV1dLCJhdWQiOlsidXJuOnNlcnZpY2U6aW1hZ2Uub3BlcmF0aW9ucyJdfQ.yB-7nCDhli1Tj6lVuPUp61xMYMY8ijDH0Dt0Oq36D9c', N'https://www.youtube.com/embed/0e3GPea1Tyg')
INSERT [dbo].[Movie] ([Id], [Title], [Genre], [Country], [ReleaseYear], [Duration], [Description], [PosterUrl], [VideoUrl]) VALUES (11, N'Avatar', N'Hành động, Viễn tưởng, Tình cảm, Hài hước, Phiêu lưu, Kịch tính, Gia đình, Chiến tranh, Tâm lý', N'Mỹ', 2009, N'195 phút', N'Avatar (còn được tiếp thị là James Cameron''s Avatar) là một bộ phim điện ảnh Anh – Mỹ thuộc thể loại sử thi – khoa học viễn tưởng ra mắt vào năm 2009 do James Cameron đạo diễn, viết kịch bản, đồng sản xuất và đồng biên tập, với sự tham gia diễn xuất của các diễn viên gồm Sam Worthington, Zoe Saldana, Stephen Lang, Michelle Rodriguez, và Sigourney Weaver. Lấy bối cảnh vào giữa thế kỷ 22, khi con người đang xâm chiếm Pandora, một mặt trăng tươi tốt ở được của một hành tinh khí khổng lồ trong hệ sao Alpha Centauri, để khai thác khoáng sản quý giá unobtanium. Việc mở rộng thuộc địa khai thác mỏ đe dọa sự tồn tại liên tục của bộ tộc địa phương Na''vi, một loài hình người bản địa của Pandora.', N'https://tse1.mm.bing.net/th/id/OIP.lsyx5H7-NVMaVV81D1pYdQHaLH?r=0&rs=1&pid=ImgDetMain&o=7&rm=3', N'https://www.youtube.com/embed/i8fk7tLf8zc')
INSERT [dbo].[Movie] ([Id], [Title], [Genre], [Country], [ReleaseYear], [Duration], [Description], [PosterUrl], [VideoUrl]) VALUES (12, N'Doraemon: Nobita Và Bản Giao hưởng Địa Cầu', N'Hành động, Viễn tưởng, Tình cảm, Hài hước, Hoạt hình, Gia đình', N'Nhật', 2024, N'107 phút', N'Khi Nobita tình cờ gặp một cô gái bí ẩn tên là Mikka – người có khả năng giao tiếp bằng âm nhạc – cậu bị cuốn vào một hành trình phiêu lưu kỳ lạ đầy âm thanh và cảm xúc. Cùng Doraemon và các bạn, Nobita phát hiện ra một thế giới nơi âm nhạc không chỉ là ngôn ngữ mà còn là sức mạnh giữ gìn sự cân bằng cho Trái Đất.

Tuy nhiên, thế giới ấy đang bị đe dọa bởi một thế lực muốn biến âm nhạc thành công cụ hủy diệt. Nobita, Doraemon và nhóm bạn phải hợp sức sáng tạo ra một “bản giao hưởng mới” để cứu lấy hành tinh và những người họ yêu thương.

💫 Một hành trình đầy cảm xúc, kết hợp giữa công nghệ tương lai và vẻ đẹp của âm nhạc – bộ phim là món quà tuyệt vời về tình bạn, sự đồng cảm và thông điệp yêu thương Trái Đất.', N'https://cinema.momocdn.net/img/57932774564813069-sKwOXRajl9YfnXHoisxSScs36YS.jpg', N'https://www.youtube.com/embed/Zt7_nRqAT8g')
INSERT [dbo].[Movie] ([Id], [Title], [Genre], [Country], [ReleaseYear], [Duration], [Description], [PosterUrl], [VideoUrl]) VALUES (13, N'Blade Runner 2049', N'Cyberpunk, Sci-Fi', N'Mỹ', 2017, N'164 phút', N'K, một thợ săn robot thế hệ mới của sở cảnh sát Los Angeles, phát hiện một bí mật động trời có khả năng hủy diệt những gì còn lại của nhân loại.', N'https://image.tmdb.org/t/p/original/lOqJGrDhForxVbfhstTAHhi1qMS.jpg', N'https://www.youtube.com/embed/g6u33j_T5VQ')
INSERT [dbo].[Movie] ([Id], [Title], [Genre], [Country], [ReleaseYear], [Duration], [Description], [PosterUrl], [VideoUrl]) VALUES (14, N'Cyberpunk: Edgerunners', N'Anime, Cyberpunk', N'Nhật Bản', 2022, N'240 phút', N'Câu chuyện về một đứa trẻ đường phố cố gắng sống sót trong một thành phố tương lai bị ám ảnh bởi công nghệ và biến đổi cơ thể.', N'https://cdn-l-cyberpunk.cdprojektred.com/edgerunners/Cyberpunk-Edgerunners-S1-Poster-en.jpg', N'https://www.youtube.com/embed/W3ALmWXaSSc')
INSERT [dbo].[Movie] ([Id], [Title], [Genre], [Country], [ReleaseYear], [Duration], [Description], [PosterUrl], [VideoUrl]) VALUES (15, N'The Matrix Resurrections', N'Sci-Fi, Ma Trận', N'Mỹ', 2021, N'148 phút', N'Trở lại một thế giới có hai thực tế: một, cuộc sống hàng ngày; hai, những gì nằm sau nó. Neo phải chọn đi theo thỏ trắng một lần nữa.', N'https://th.bing.com/th/id/R.9980abc409f94b9eb6c933c6655064a2?rik=Qyo6%2fzkYDTcEZw&pid=ImgRaw&r=0', N'https://www.youtube.com/embed/trOsnsobcso')
INSERT [dbo].[Movie] ([Id], [Title], [Genre], [Country], [ReleaseYear], [Duration], [Description], [PosterUrl], [VideoUrl]) VALUES (16, N'Ghost in the Shell', N'Anime, Cyberpunk', N'Nhật Bản', 1995, N'83 phút', N'Năm 2029, nữ điệp viên cyborg chế tạo hoàn toàn bằng máy móc Motoko Kusanagi săn lùng một hacker bí ẩn được gọi là Puppet Master.', N'https://tse4.mm.bing.net/th/id/OIP.q_RCfn9s4MhTY7hk38xijAHaLH?r=0&rs=1&pid=ImgDetMain&o=7&rm=3', N'https://www.youtube.com/embed/msUF-nAe9uw')
INSERT [dbo].[Movie] ([Id], [Title], [Genre], [Country], [ReleaseYear], [Duration], [Description], [PosterUrl], [VideoUrl]) VALUES (17, N'Alita: Battle Angel', N'Sci-Fi', N'Mỹ', 2019, N'122 phút', N'Một cyborg bị bỏ rơi được hồi sinh nhưng cô không thể nhớ mình là ai. Cô phải đi tìm công lý và quá khứ của chính mình.', N'https://static1.tribute.ca/poster/660x980/alita-battle-angel-148814.jpg', N'https://www.youtube.com/embed/C8FVsfcOW-I')
INSERT [dbo].[Movie] ([Id], [Title], [Genre], [Country], [ReleaseYear], [Duration], [Description], [PosterUrl], [VideoUrl]) VALUES (18, N'Akira', N'Anime, Hậu Tận Thế, Siêu Năng Lực', N'Nhật Bản', 1988, N'124 phút', N'Tại một Neo-Tokyo thời hậu tận thế năm 2019, một dự án quân sự bí mật đã biến một thành viên băng đảng mô tô thành một kẻ tâm thần có siêu năng lực hủy diệt.', N'https://static1.cbrimages.com/wordpress/wp-content/uploads/sharedimages/2024/04/akira-1988-anime-poster.jpg', N'https://www.youtube.com/embed/nA8KmHC2Z-g')
SET IDENTITY_INSERT [dbo].[Movie] OFF
GO
ALTER TABLE [dbo].[Review] ADD  DEFAULT (N'') FOR [UserName]
GO
ALTER TABLE [dbo].[Review] ADD  DEFAULT (N'') FOR [Content]
GO
ALTER TABLE [dbo].[Review] ADD  DEFAULT ((0)) FOR [LikesCount]
GO
ALTER TABLE [dbo].[Review] ADD  DEFAULT (N'') FOR [UserAvatar]
GO
ALTER TABLE [dbo].[Review] ADD  DEFAULT (N'') FOR [LikedByUsers]
GO
ALTER TABLE [dbo].[AspNetRoleClaims]  WITH CHECK ADD  CONSTRAINT [FK_AspNetRoleClaims_AspNetRoles_RoleId] FOREIGN KEY([RoleId])
REFERENCES [dbo].[AspNetRoles] ([Id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[AspNetRoleClaims] CHECK CONSTRAINT [FK_AspNetRoleClaims_AspNetRoles_RoleId]
GO
ALTER TABLE [dbo].[AspNetUserClaims]  WITH CHECK ADD  CONSTRAINT [FK_AspNetUserClaims_AspNetUsers_UserId] FOREIGN KEY([UserId])
REFERENCES [dbo].[AspNetUsers] ([Id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[AspNetUserClaims] CHECK CONSTRAINT [FK_AspNetUserClaims_AspNetUsers_UserId]
GO
ALTER TABLE [dbo].[AspNetUserLogins]  WITH CHECK ADD  CONSTRAINT [FK_AspNetUserLogins_AspNetUsers_UserId] FOREIGN KEY([UserId])
REFERENCES [dbo].[AspNetUsers] ([Id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[AspNetUserLogins] CHECK CONSTRAINT [FK_AspNetUserLogins_AspNetUsers_UserId]
GO
ALTER TABLE [dbo].[AspNetUserRoles]  WITH CHECK ADD  CONSTRAINT [FK_AspNetUserRoles_AspNetRoles_RoleId] FOREIGN KEY([RoleId])
REFERENCES [dbo].[AspNetRoles] ([Id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[AspNetUserRoles] CHECK CONSTRAINT [FK_AspNetUserRoles_AspNetRoles_RoleId]
GO
ALTER TABLE [dbo].[AspNetUserRoles]  WITH CHECK ADD  CONSTRAINT [FK_AspNetUserRoles_AspNetUsers_UserId] FOREIGN KEY([UserId])
REFERENCES [dbo].[AspNetUsers] ([Id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[AspNetUserRoles] CHECK CONSTRAINT [FK_AspNetUserRoles_AspNetUsers_UserId]
GO
ALTER TABLE [dbo].[AspNetUserTokens]  WITH CHECK ADD  CONSTRAINT [FK_AspNetUserTokens_AspNetUsers_UserId] FOREIGN KEY([UserId])
REFERENCES [dbo].[AspNetUsers] ([Id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[AspNetUserTokens] CHECK CONSTRAINT [FK_AspNetUserTokens_AspNetUsers_UserId]
GO
ALTER TABLE [dbo].[Favorite]  WITH CHECK ADD  CONSTRAINT [FK_Favorite_Movie_MovieId] FOREIGN KEY([MovieId])
REFERENCES [dbo].[Movie] ([Id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[Favorite] CHECK CONSTRAINT [FK_Favorite_Movie_MovieId]
GO
ALTER TABLE [dbo].[Review]  WITH CHECK ADD  CONSTRAINT [FK_Review_AspNetUsers_UserId] FOREIGN KEY([UserId])
REFERENCES [dbo].[AspNetUsers] ([Id])
GO
ALTER TABLE [dbo].[Review] CHECK CONSTRAINT [FK_Review_AspNetUsers_UserId]
GO
ALTER TABLE [dbo].[Review]  WITH CHECK ADD  CONSTRAINT [FK_Review_Movie_MovieId] FOREIGN KEY([MovieId])
REFERENCES [dbo].[Movie] ([Id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[Review] CHECK CONSTRAINT [FK_Review_Movie_MovieId]
GO
ALTER TABLE [dbo].[WatchLog]  WITH CHECK ADD  CONSTRAINT [FK_WatchLog_Movie_MovieId] FOREIGN KEY([MovieId])
REFERENCES [dbo].[Movie] ([Id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[WatchLog] CHECK CONSTRAINT [FK_WatchLog_Movie_MovieId]
GO

