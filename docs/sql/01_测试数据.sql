USE [cms8db];
GO

/* 题库表（QuestionBanks）测试数据 - 共15条
   适配大专/本科教育，涵盖常见通识与专业基础课程。
   注意：请确保 CourseId 与课程表中的课程ID对应；若无外键也可直接插入用于联调。
*/

INSERT INTO [dbo].[QuestionBanks]
([Name],[Description],[CourseId],[IsActive],[SortOrder],[Cover],[Tags],[QuestionCount],[CreatedTime],[CreatedBy],[ModifiedTime],[ModifiedBy])
VALUES
(N'计算机基础题库（大专/本科）', N'面向大专及本科阶段的计算机基础核心知识题库，覆盖计算机组成、操作系统、计算机网络与办公应用，难度从入门到进阶。', 1001, 1, 100, N'/upload/questionbanks/cs-basic.jpg', N'计算机基础,操作系统,网络,办公软件', 120, SYSUTCDATETIME(), N'seed', NULL, NULL),

(N'数据结构与算法题库', N'针对大专/本科阶段常见的数据结构（线性表、栈队列、树、图）与算法（排序、查找、递归、动态规划）设计高质量练习。', 1002, 1, 110, N'/upload/questionbanks/dsa.jpg', N'数据结构,算法,排序,查找,递归', 180, SYSUTCDATETIME(), N'seed', NULL, NULL),

(N'高等数学题库', N'覆盖极限、导数与微分、积分、向量与多元函数微积分、微分方程等核心模块，适合大专/本科工科与理科基础训练。', 1003, 1, 120, N'/upload/questionbanks/calculus.jpg', N'高等数学,微积分,导数,积分', 200, SYSUTCDATETIME(), N'seed', NULL, NULL),

(N'大学物理题库', N'涵盖力学、热学、电磁学、光学与近代物理的基础选择题与计算题，兼顾概念与推导。', 1004, 1, 130, N'/upload/questionbanks/college-physics.jpg', N'力学,电磁学,光学,热学', 160, SYSUTCDATETIME(), N'seed', NULL, NULL),

(N'大学英语四/六级备考题库', N'围绕CET-4/6考试需求，提供词汇、语法、阅读、翻译与写作专项训练，适合大专/本科英语提升与备考。', 1005, 1, 140, N'/upload/questionbanks/cet.jpg', N'英语,CET4,CET6,阅读,写作', 300, SYSUTCDATETIME(), N'seed', NULL, NULL),

(N'线性代数题库', N'覆盖矩阵运算、行列式、线性方程组、特征值与特征向量、相似对角化等，适合工科与经管类基础课程。', 1006, 1, 150, N'/upload/questionbanks/linear-algebra.jpg', N'线性代数,矩阵,特征值', 150, SYSUTCDATETIME(), N'seed', NULL, NULL),

(N'概率论与数理统计题库', N'从随机事件与概率、随机变量及分布、数字特征到数理统计的估计与检验，覆盖应用型考点。', 1007, 1, 160, N'/upload/questionbanks/prob-stats.jpg', N'概率论,统计,分布,假设检验', 170, SYSUTCDATETIME(), N'seed', NULL, NULL),

(N'电子电路基础题库', N'涵盖电路基本定律、暂态分析、正弦稳态、电路网络定理与基本器件特性，适合电子信息/电气类专业基础练习。', 1008, 1, 170, N'/upload/questionbanks/circuit.jpg', N'电路,基尔霍夫,正弦稳态,网络定理', 140, SYSUTCDATETIME(), N'seed', NULL, NULL),

(N'机械制图与CAD题库', N'面向机类专业，覆盖投影基础、视图表达、尺寸与公差标注、常用零件表达、CAD基本操作。', 1009, 1, 180, N'/upload/questionbanks/mech-drawing.jpg', N'机械制图,CAD,公差,视图', 130, SYSUTCDATETIME(), N'seed', NULL, NULL),

(N'经济学与管理学基础题库', N'覆盖微观/宏观经济学要点、管理学基本原理、组织行为与市场分析，适合经管专业入门巩固。', 1010, 1, 190, N'/upload/questionbanks/econ-mgmt.jpg', N'经济学,管理学,微观,宏观', 125, SYSUTCDATETIME(), N'seed', NULL, NULL),

(N'心理学导论题库', N'介绍心理学基础概念、知觉与注意、学习与记忆、个性与发展、社会心理等，适合通识教育与师范专业。', 1011, 1, 200, N'/upload/questionbanks/psychology.jpg', N'心理学,记忆,社会心理', 90, SYSUTCDATETIME(), N'seed', NULL, NULL),

(N'法学基础题库', N'涵盖法理学、宪法学与民法通则等基础内容与案例判断，适合法学与公共管理相关方向。', 1012, 0, 210, N'/upload/questionbanks/law.jpg', N'法理学,宪法,民法', 80, SYSUTCDATETIME(), N'seed', NULL, NULL),

(N'土木工程材料与结构基础题库', N'围绕常用建筑材料性质、受力分析与基本构件力学性能，偏入门与考核常见点。', 1013, 1, 220, N'/upload/questionbanks/civil.jpg', N'土木,材料,结构基础', 95, SYSUTCDATETIME(), N'seed', NULL, NULL),

(N'大学化学基础题库', N'覆盖无机/有机基础、化学平衡、电化学与常见实验题，适合理工类通识教育。', 1014, 1, 230, N'/upload/questionbanks/chemistry.jpg', N'化学,有机,电化学,平衡', 155, SYSUTCDATETIME(), N'seed', NULL, NULL),

(N'教育学原理题库', N'面向师范与教育类专业，包含教育基本理论、教学与课程、德育与教育心理结合的常见考点。', 1015, 1, 240, N'/upload/questionbanks/pedagogy.jpg', N'教育学,教学论,课程论', 100, SYSUTCDATETIME(), N'seed', NULL, NULL);
GO
/* 课程表（Course）测试数据 - 共15条
   使 Course.Id 与上方题库的 CourseId 对齐（1001~1015）。
*/
SET IDENTITY_INSERT [dbo].[Course] ON;
GO
INSERT INTO [dbo].[Course]
(
    [Id],
    [Name],
    [Code],
    [Description],
    [Summary],
    [Cover],
    [Tags],
    [Type],
    [Level],
    [Status],
    [IsActive],
    [SortOrder],
    [IsRecommended],
    [IsHot],
    [Price],
    [OriginalPrice],
    [IsFree],
    [MaxStudents],
    [CurrentStudents],
    [EstimatedHours],
    [StartTime],
    [EndTime],
    [RegistrationDeadline],
    [Rating],
    [ReviewCount],
    [ViewCount],
    [FavoriteCount],
    [InstructorId],
    [CategoryId],
    [CourseCategoryId],
    [CreatedTime],
    [CreatedBy],
    [ModifiedTime],
    [ModifiedBy],
    [IsDeleted],
	[DeletedTime]
)
VALUES
(1001, N'计算机基础', N'C1001', N'计算机组成、操作系统、网络与办公应用基础', N'计算机通识基础', N'/upload/courses/cs-basic.jpg', N'计算机基础,入门', 1, 1, 1,
 1  , 100, 0, 0, 0, NULL, 1, 200, 0, NULL, NULL, NULL, NULL, 5.3, 0, 0, 0, NULL, NULL, NULL, SYSUTCDATETIME(),
 N'seed', NULL, NULL, 0, NULL),
(1002, N'数据结构与算法', N'C1002', N'线性表、树、图、排序与查找等', N'DSA基础', N'/upload/courses/dsa.jpg', N'数据结构,算法', 1, 2, 1, 1, 110, 0,
 0, 0, NULL, 0, 150, 0, NULL, NULL, NULL, NULL, 5.3, 1200, 60, 0, NULL, NULL, NULL, SYSUTCDATETIME(), N'seed', NULL,
 NULL, 0, NULL),
(1003, N'高等数学', N'C1003', N'极限、导数、积分、多元微积分', N'工科高数', N'/upload/courses/calculus.jpg', N'高等数学,微积分', 1, 2, 1, 1, 120, 0,
 0, 0, NULL, 0, 180, 0, NULL, NULL, NULL, NULL, 1.0, 0, 0, 0, NULL, NULL, NULL, SYSUTCDATETIME(), N'seed', NULL, NULL,
 0, NULL),
(1004, N'大学物理', N'C1004', N'力学、热学、电磁学、光学', N'理工基础物理', N'/upload/courses/college-physics.jpg', N'物理,电磁,力学', 1, 2, 1, 1,
 130, 0, 0, 0, NULL, 0, 160, 0, NULL, NULL, NULL, NULL, 2.0, 0, 0, 0, NULL, NULL, NULL, SYSUTCDATETIME(), N'seed',
 NULL, NULL, 0, NULL),
(1005, N'大学英语（四/六级）', N'C1005', N'四/六级应试与能力提升', N'英语能力', N'/upload/courses/cet.jpg', N'英语,CET4,CET6', 1, 1, 1, 1, 140,
 0, 0, NULL, NULL, 1, 200, 0, NULL, NULL, NULL, NULL, 2.34, 800, 150, 0, NULL, NULL, NULL, SYSUTCDATETIME(), N'seed',
 NULL, NULL, 0, NULL),
(1006, N'线性代数', N'C1006', N'矩阵、行列式、特征值与向量', N'线代基础', N'/upload/courses/linear-algebra.jpg', N'线性代数,矩阵', 1, 2, 1, 1,
 150, 0, 0, 0, NULL, 0, 120, 0, NULL, NULL, NULL, NULL, 2.3, 400, 80, 0, NULL, NULL, NULL, SYSUTCDATETIME(), N'seed',
 NULL, NULL, 0, NULL),
(1007, N'概率论与数理统计', N'C1007', N'随机变量、分布及统计推断', N'概率统计', N'/upload/courses/prob-stats.jpg', N'概率,统计', 1, 2, 1, 1, 160,
 0, 0, 0, NULL, 0, 140, 0, NULL, NULL, NULL, NULL, 1.25, 0, 0, 0, NULL, NULL, NULL, SYSUTCDATETIME(), N'seed', NULL,
 NULL, 0, NULL),
(1008, N'电子电路基础', N'C1008', N'电路分析与基本器件', N'电路基础', N'/upload/courses/circuit.jpg', N'电路,网络定理', 1, 2, 1, 1, 170, 0, 0,
 0, NULL, 0, 120, 0, NULL, NULL, NULL, NULL, 0.34, 0, 0, 0, NULL, NULL, NULL, SYSUTCDATETIME(), N'seed', NULL, NULL, 0,
 NULL),
(1009, N'机械制图与CAD', N'C1009', N'机械制图规范与CAD操作', N'制图CAD', N'/upload/courses/mech-drawing.jpg', N'机械制图,CAD', 1, 1, 1, 1,
 180, 0, 0, 0, NULL, 0, 100, 0, NULL, NULL, NULL, NULL, 0.55, 0, 0, 0, NULL, NULL, NULL, SYSUTCDATETIME(), N'seed',
 NULL, NULL, 0, NULL),
(1010, N'经济学与管理学基础', N'C1010', N'微观/宏观与管理学原理', N'经管入门', N'/upload/courses/econ-mgmt.jpg', N'经济,管理', 1, 1, 1, 1, 190, 0,
 0, NULL, NULL, 1, 300, 0, NULL, NULL, NULL, NULL, 8.24, 1200, 300, 0, NULL, NULL, NULL, SYSUTCDATETIME(), N'seed',
 NULL, NULL, 0, NULL),
(1011, N'心理学导论', N'C1011', N'知觉、记忆、学习与社会心理', N'心理学通识', N'/upload/courses/psychology.jpg', N'心理学,记忆', 1, 1, 1, 1, 200,
 0, 0, 0, NULL, 0, 90, 0, NULL, NULL, NULL, NULL, 0.94, 0, 0, 0, NULL, NULL, NULL, SYSUTCDATETIME(), N'seed', NULL,
 NULL, 0, NULL),
(1012, N'法学基础', N'C1012', N'法理、宪法与民法通则', N'法律基础', N'/upload/courses/law.jpg', N'法学,宪法', 1, 1, 1, 0, 210, 0, 0, 0, NULL,
 0, 80, 0, NULL, NULL, NULL, NULL, 0.64, 0, 0, 0, NULL, NULL, NULL, SYSUTCDATETIME(), N'seed', NULL, NULL, 0, NULL),
(1013, N'土木工程材料与结构基础', N'C1013', N'建筑材料性质与结构基本受力', N'土木入门', N'/upload/courses/civil.jpg', N'土木,结构', 1, 2, 1, 1, 220, 0,
 0, 0, NULL, 0, 95, 0, NULL, NULL, NULL, NULL, 0.94, 0, 0, 0, NULL, NULL, NULL, SYSUTCDATETIME(), N'seed', NULL, NULL,
 0, NULL),
(1014, N'大学化学基础', N'C1014', N'无机/有机基础、电化学与实验', N'化学通识', N'/upload/courses/chemistry.jpg', N'化学,电化学', 1, 1, 1, 1, 230,
 0, 0, 0, NULL, 0, 155, 0, NULL, NULL, NULL, NULL, 0.84, 0, 0, 0, NULL, NULL, NULL, SYSUTCDATETIME(), N'seed', NULL,
 NULL, 0, NULL),
(1015, N'教育学原理', N'C1015', N'教育基本理论与教学、课程', N'教育学基础', N'/upload/courses/pedagogy.jpg', N'教育学,课程', 1, 1, 1, 1, 240, 0,
 0, 0, NULL, 0, 100, 0, NULL, NULL, NULL, NULL, 0.64, 0, 0, 0, NULL, NULL, NULL, SYSUTCDATETIME(), N'seed', NULL, NULL,
 0, NULL);
GO
SET IDENTITY_INSERT [dbo].[Course] OFF;
GO
