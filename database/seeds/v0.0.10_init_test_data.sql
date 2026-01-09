-- 后续废弃 使用code first 的方式来生成演示数据
USE [EDUA];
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


-- 插入题目分类测试数据
USE [EDUA];
GO
SET NOCOUNT ON;

-- 预取题库与课程ID（仅关联两个题库）
DECLARE @BankCS  bigint = (SELECT TOP (1) Id FROM dbo.QuestionBanks WHERE [Name]=N'计算机基础题库（大专/本科）');
DECLARE @BankDSA bigint = (SELECT TOP (1) Id FROM dbo.QuestionBanks WHERE [Name]=N'数据结构与算法题库');

-- 兜底（如未找到则按常见自增顺序回退为 1/2）
IF @BankCS  IS NULL SET @BankCS  = 1;
IF @BankDSA IS NULL SET @BankDSA = 2;

DECLARE @CourseCS  bigint = (SELECT TOP (1) CourseId FROM dbo.QuestionBanks WHERE Id=@BankCS);
DECLARE @CourseDSA bigint = (SELECT TOP (1) CourseId FROM dbo.QuestionBanks WHERE Id=@BankDSA);

DECLARE @NowUtc   datetime2(7) = SYSUTCDATETIME();
DECLARE @CreatedBy nvarchar(100) = N'seed';

-- 插入 20 条，最多 3 级（Path 采用 “,祖先...,自己,” 形式；Level=1/2/3）
-- 为确保 Path 正确，先插入占位 Path=''，再更新为实际路径

/* -------------------------- 计算机基础题库（@BankCS）共 10 条 -------------------------- */
-- Root 1: 操作系统
INSERT INTO dbo.QuestionCategories
([Name],[Description],[ParentId],[QuestionBankId],[CourseId],[Level],[Path],[SortOrder],[Icon],[QuestionCount],
 [CreatedTime],[CreatedBy],[ModifiedTime],[ModifiedBy],[Code],[Cover],[DeletedTime],[Enable],[ExtendedProperties],[IsActive],[IsDeleted])
VALUES
(N'操作系统', N'进程、内存、文件等核心模块', NULL, @BankCS, @CourseCS, 1, N'', 100, N'cpu', 0,
 @NowUtc, @CreatedBy, NULL, NULL, N'QC-CS-OS', N'/upload/qc/os.jpg', NULL, 1, NULL, 1, 0);
DECLARE @Cat_OS bigint = SCOPE_IDENTITY();
UPDATE dbo.QuestionCategories SET [Path] = N',' + CAST(@Cat_OS AS nvarchar(50)) + N',' WHERE Id=@Cat_OS;

-- OS 子类1：进程与线程
INSERT INTO dbo.QuestionCategories
([Name],[Description],[ParentId],[QuestionBankId],[CourseId],[Level],[Path],[SortOrder],[Icon],[QuestionCount],
 [CreatedTime],[CreatedBy],[ModifiedTime],[ModifiedBy],[Code],[Cover],[DeletedTime],[Enable],[ExtendedProperties],[IsActive],[IsDeleted])
VALUES
(N'进程与线程', N'进程状态、调度、线程模型等', @Cat_OS, @BankCS, @CourseCS, 2, N'', 110, N'timer', 0,
 @NowUtc, @CreatedBy, NULL, NULL, N'QC-CS-OS-PT', N'/upload/qc/os-pt.jpg', NULL, 1, NULL, 1, 0);
DECLARE @Cat_OS_PT bigint = SCOPE_IDENTITY();
UPDATE dbo.QuestionCategories
SET [Path] = (SELECT [Path] FROM dbo.QuestionCategories WHERE Id=@Cat_OS) + CAST(@Cat_OS_PT AS nvarchar(50)) + N','
WHERE Id=@Cat_OS_PT;

-- OS 子类2：内存管理
INSERT INTO dbo.QuestionCategories
([Name],[Description],[ParentId],[QuestionBankId],[CourseId],[Level],[Path],[SortOrder],[Icon],[QuestionCount],
 [CreatedTime],[CreatedBy],[ModifiedTime],[ModifiedBy],[Code],[Cover],[DeletedTime],[Enable],[ExtendedProperties],[IsActive],[IsDeleted])
VALUES
(N'内存管理', N'分页、分段、虚拟内存等', @Cat_OS, @BankCS, @CourseCS, 2, N'', 120, N'memory', 0,
 @NowUtc, @CreatedBy, NULL, NULL, N'QC-CS-OS-MM', N'/upload/qc/os-mm.jpg', NULL, 1, NULL, 1, 0);
DECLARE @Cat_OS_MM bigint = SCOPE_IDENTITY();
UPDATE dbo.QuestionCategories
SET [Path] = (SELECT [Path] FROM dbo.QuestionCategories WHERE Id=@Cat_OS) + CAST(@Cat_OS_MM AS nvarchar(50)) + N','
WHERE Id=@Cat_OS_MM;

-- OS 孙类：分页与分段
INSERT INTO dbo.QuestionCategories
([Name],[Description],[ParentId],[QuestionBankId],[CourseId],[Level],[Path],[SortOrder],[Icon],[QuestionCount],
 [CreatedTime],[CreatedBy],[ModifiedTime],[ModifiedBy],[Code],[Cover],[DeletedTime],[Enable],[ExtendedProperties],[IsActive],[IsDeleted])
VALUES
(N'分页与分段', N'分页/分段内存管理对比与转换', @Cat_OS_MM, @BankCS, @CourseCS, 3, N'', 130, N'grid', 0,
 @NowUtc, @CreatedBy, NULL, NULL, N'QC-CS-OS-PAGE', N'/upload/qc/os-page.jpg', NULL, 1, NULL, 1, 0);
DECLARE @Cat_OS_PAGE bigint = SCOPE_IDENTITY();
UPDATE dbo.QuestionCategories
SET [Path] = (SELECT [Path] FROM dbo.QuestionCategories WHERE Id=@Cat_OS_MM) + CAST(@Cat_OS_PAGE AS nvarchar(50)) + N','
WHERE Id=@Cat_OS_PAGE;

-- Root 2: 计算机网络
INSERT INTO dbo.QuestionCategories
([Name],[Description],[ParentId],[QuestionBankId],[CourseId],[Level],[Path],[SortOrder],[Icon],[QuestionCount],
 [CreatedTime],[CreatedBy],[ModifiedTime],[ModifiedBy],[Code],[Cover],[DeletedTime],[Enable],[ExtendedProperties],[IsActive],[IsDeleted])
VALUES
(N'计算机网络', N'网络模型、协议与传输控制', NULL, @BankCS, @CourseCS, 1, N'', 200, N'network', 0,
 @NowUtc, @CreatedBy, NULL, NULL, N'QC-CS-NET', N'/upload/qc/net.jpg', NULL, 1, NULL, 1, 0);
DECLARE @Cat_NET bigint = SCOPE_IDENTITY();
UPDATE dbo.QuestionCategories SET [Path] = N',' + CAST(@Cat_NET AS nvarchar(50)) + N',' WHERE Id=@Cat_NET;

-- NET 子类1：网络模型
INSERT INTO dbo.QuestionCategories
([Name],[Description],[ParentId],[QuestionBankId],[CourseId],[Level],[Path],[SortOrder],[Icon],[QuestionCount],
 [CreatedTime],[CreatedBy],[ModifiedTime],[ModifiedBy],[Code],[Cover],[DeletedTime],[Enable],[ExtendedProperties],[IsActive],[IsDeleted])
VALUES
(N'网络模型', N'OSI 与 TCP/IP 分层模型', @Cat_NET, @BankCS, @CourseCS, 2, N'', 210, N'layer', 0,
 @NowUtc, @CreatedBy, NULL, NULL, N'QC-CS-NET-REF', N'/upload/qc/net-ref.jpg', NULL, 1, NULL, 1, 0);
DECLARE @Cat_NET_REF bigint = SCOPE_IDENTITY();
UPDATE dbo.QuestionCategories
SET [Path] = (SELECT [Path] FROM dbo.QuestionCategories WHERE Id=@Cat_NET) + CAST(@Cat_NET_REF AS nvarchar(50)) + N','
WHERE Id=@Cat_NET_REF;

-- NET 子类2：传输控制
INSERT INTO dbo.QuestionCategories
([Name],[Description],[ParentId],[QuestionBankId],[CourseId],[Level],[Path],[SortOrder],[Icon],[QuestionCount],
 [CreatedTime],[CreatedBy],[ModifiedTime],[ModifiedBy],[Code],[Cover],[DeletedTime],[Enable],[ExtendedProperties],[IsActive],[IsDeleted])
VALUES
(N'传输控制', N'TCP/UDP、拥塞控制等', @Cat_NET, @BankCS, @CourseCS, 2, N'', 220, N'tcp', 0,
 @NowUtc, @CreatedBy, NULL, NULL, N'QC-CS-NET-TCP', N'/upload/qc/net-tcp.jpg', NULL, 1, NULL, 1, 0);
DECLARE @Cat_NET_TCP bigint = SCOPE_IDENTITY();
UPDATE dbo.QuestionCategories
SET [Path] = (SELECT [Path] FROM dbo.QuestionCategories WHERE Id=@Cat_NET) + CAST(@Cat_NET_TCP AS nvarchar(50)) + N','
WHERE Id=@Cat_NET_TCP;

-- NET 孙类：TCP/IP 分层
INSERT INTO dbo.QuestionCategories
([Name],[Description],[ParentId],[QuestionBankId],[CourseId],[Level],[Path],[SortOrder],[Icon],[QuestionCount],
 [CreatedTime],[CreatedBy],[ModifiedTime],[ModifiedBy],[Code],[Cover],[DeletedTime],[Enable],[ExtendedProperties],[IsActive],[IsDeleted])
VALUES
(N'TCP/IP分层', N'链路、网络、传输、应用分层细节', @Cat_NET_REF, @BankCS, @CourseCS, 3, N'', 230, N'tcpip', 0,
 @NowUtc, @CreatedBy, NULL, NULL, N'QC-CS-NET-TCPIP', N'/upload/qc/net-tcpip.jpg', NULL, 1, NULL, 1, 0);
DECLARE @Cat_NET_TCPIP bigint = SCOPE_IDENTITY();
UPDATE dbo.QuestionCategories
SET [Path] = (SELECT [Path] FROM dbo.QuestionCategories WHERE Id=@Cat_NET_REF) + CAST(@Cat_NET_TCPIP AS nvarchar(50)) + N','
WHERE Id=@Cat_NET_TCPIP;

-- Root 3: 办公软件
INSERT INTO dbo.QuestionCategories
([Name],[Description],[ParentId],[QuestionBankId],[CourseId],[Level],[Path],[SortOrder],[Icon],[QuestionCount],
 [CreatedTime],[CreatedBy],[ModifiedTime],[ModifiedBy],[Code],[Cover],[DeletedTime],[Enable],[ExtendedProperties],[IsActive],[IsDeleted])
VALUES
(N'办公软件', N'常用办公应用与技巧', NULL, @BankCS, @CourseCS, 1, N'', 300, N'office', 0,
 @NowUtc, @CreatedBy, NULL, NULL, N'QC-CS-OFFICE', N'/upload/qc/office.jpg', NULL, 1, NULL, 1, 0);
DECLARE @Cat_OFF bigint = SCOPE_IDENTITY();
UPDATE dbo.QuestionCategories SET [Path] = N',' + CAST(@Cat_OFF AS nvarchar(50)) + N',' WHERE Id=@Cat_OFF;

-- OFF 子类：Excel
INSERT INTO dbo.QuestionCategories
([Name],[Description],[ParentId],[QuestionBankId],[CourseId],[Level],[Path],[SortOrder],[Icon],[QuestionCount],
 [CreatedTime],[CreatedBy],[ModifiedTime],[ModifiedBy],[Code],[Cover],[DeletedTime],[Enable],[ExtendedProperties],[IsActive],[IsDeleted])
VALUES
(N'Excel', N'数据处理、函数与图表', @Cat_OFF, @BankCS, @CourseCS, 2, N'', 310, N'excel', 0,
 @NowUtc, @CreatedBy, NULL, NULL, N'QC-CS-OFF-EXCEL', N'/upload/qc/office-excel.jpg', NULL, 1, NULL, 1, 0);
DECLARE @Cat_OFF_XL bigint = SCOPE_IDENTITY();
UPDATE dbo.QuestionCategories
SET [Path] = (SELECT [Path] FROM dbo.QuestionCategories WHERE Id=@Cat_OFF) + CAST(@Cat_OFF_XL AS nvarchar(50)) + N','
WHERE Id=@Cat_OFF_XL;

/* ----------------------- 数据结构与算法题库（@BankDSA）共 10 条 ----------------------- */
-- Root 4: 线性表
INSERT INTO dbo.QuestionCategories
([Name],[Description],[ParentId],[QuestionBankId],[CourseId],[Level],[Path],[SortOrder],[Icon],[QuestionCount],
 [CreatedTime],[CreatedBy],[ModifiedTime],[ModifiedBy],[Code],[Cover],[DeletedTime],[Enable],[ExtendedProperties],[IsActive],[IsDeleted])
VALUES
(N'线性表', N'顺序表与链表基础', NULL, @BankDSA, @CourseDSA, 1, N'', 400, N'list', 0,
 @NowUtc, @CreatedBy, NULL, NULL, N'QC-DSA-LIST', N'/upload/qc/dsa-list.jpg', NULL, 1, NULL, 1, 0);
DECLARE @Cat_LIST bigint = SCOPE_IDENTITY();
UPDATE dbo.QuestionCategories SET [Path] = N',' + CAST(@Cat_LIST AS nvarchar(50)) + N',' WHERE Id=@Cat_LIST;

-- LIST 子类1：顺序表
INSERT INTO dbo.QuestionCategories
([Name],[Description],[ParentId],[QuestionBankId],[CourseId],[Level],[Path],[SortOrder],[Icon],[QuestionCount],
 [CreatedTime],[CreatedBy],[ModifiedTime],[ModifiedBy],[Code],[Cover],[DeletedTime],[Enable],[ExtendedProperties],[IsActive],[IsDeleted])
VALUES
(N'顺序表', N'数组实现与复杂度分析', @Cat_LIST, @BankDSA, @CourseDSA, 2, N'', 410, N'array', 0,
 @NowUtc, @CreatedBy, NULL, NULL, N'QC-DSA-LIST-SEQ', N'/upload/qc/dsa-array.jpg', NULL, 1, NULL, 1, 0);
DECLARE @Cat_LIST_SEQ bigint = SCOPE_IDENTITY();
UPDATE dbo.QuestionCategories
SET [Path] = (SELECT [Path] FROM dbo.QuestionCategories WHERE Id=@Cat_LIST) + CAST(@Cat_LIST_SEQ AS nvarchar(50)) + N','
WHERE Id=@Cat_LIST_SEQ;

-- LIST 子类2：链表
INSERT INTO dbo.QuestionCategories
([Name],[Description],[ParentId],[QuestionBankId],[CourseId],[Level],[Path],[SortOrder],[Icon],[QuestionCount],
 [CreatedTime],[CreatedBy],[ModifiedTime],[ModifiedBy],[Code],[Cover],[DeletedTime],[Enable],[ExtendedProperties],[IsActive],[IsDeleted])
VALUES
(N'链表', N'单链表、双向链表与操作', @Cat_LIST, @BankDSA, @CourseDSA, 2, N'', 420, N'link', 0,
 @NowUtc, @CreatedBy, NULL, NULL, N'QC-DSA-LIST-LINK', N'/upload/qc/dsa-list.jpg', NULL, 1, NULL, 1, 0);
DECLARE @Cat_LIST_LINK bigint = SCOPE_IDENTITY();
UPDATE dbo.QuestionCategories
SET [Path] = (SELECT [Path] FROM dbo.QuestionCategories WHERE Id=@Cat_LIST) + CAST(@Cat_LIST_LINK AS nvarchar(50)) + N','
WHERE Id=@Cat_LIST_LINK;

-- LIST 孙类：双向链表
INSERT INTO dbo.QuestionCategories
([Name],[Description],[ParentId],[QuestionBankId],[CourseId],[Level],[Path],[SortOrder],[Icon],[QuestionCount],
 [CreatedTime],[CreatedBy],[ModifiedTime],[ModifiedBy],[Code],[Cover],[DeletedTime],[Enable],[ExtendedProperties],[IsActive],[IsDeleted])
VALUES
(N'双向链表', N'前驱/后继与插入删除实现', @Cat_LIST_LINK, @BankDSA, @CourseDSA, 3, N'', 430, N'double', 0,
 @NowUtc, @CreatedBy, NULL, NULL, N'QC-DSA-LIST-DLINK', N'/upload/qc/dsa-dlist.jpg', NULL, 1, NULL, 1, 0);
DECLARE @Cat_LIST_DLINK bigint = SCOPE_IDENTITY();
UPDATE dbo.QuestionCategories
SET [Path] = (SELECT [Path] FROM dbo.QuestionCategories WHERE Id=@Cat_LIST_LINK) + CAST(@Cat_LIST_DLINK AS nvarchar(50)) + N','
WHERE Id=@Cat_LIST_DLINK;

-- Root 5: 树结构
INSERT INTO dbo.QuestionCategories
([Name],[Description],[ParentId],[QuestionBankId],[CourseId],[Level],[Path],[SortOrder],[Icon],[QuestionCount],
 [CreatedTime],[CreatedBy],[ModifiedTime],[ModifiedBy],[Code],[Cover],[DeletedTime],[Enable],[ExtendedProperties],[IsActive],[IsDeleted])
VALUES
(N'树结构', N'遍历、二叉树与平衡树', NULL, @BankDSA, @CourseDSA, 1, N'', 500, N'tree', 0,
 @NowUtc, @CreatedBy, NULL, NULL, N'QC-DSA-TREE', N'/upload/qc/dsa-tree.jpg', NULL, 1, NULL, 1, 0);
DECLARE @Cat_TREE bigint = SCOPE_IDENTITY();
UPDATE dbo.QuestionCategories SET [Path] = N',' + CAST(@Cat_TREE AS nvarchar(50)) + N',' WHERE Id=@Cat_TREE;

-- TREE 子类1：二叉树
INSERT INTO dbo.QuestionCategories
([Name],[Description],[ParentId],[QuestionBankId],[CourseId],[Level],[Path],[SortOrder],[Icon],[QuestionCount],
 [CreatedTime],[CreatedBy],[ModifiedTime],[ModifiedBy],[Code],[Cover],[DeletedTime],[Enable],[ExtendedProperties],[IsActive],[IsDeleted])
VALUES
(N'二叉树', N'遍历/递归与非递归实现', @Cat_TREE, @BankDSA, @CourseDSA, 2, N'', 510, N'btree', 0,
 @NowUtc, @CreatedBy, NULL, NULL, N'QC-DSA-TREE-BIN', N'/upload/qc/dsa-btree.jpg', NULL, 1, NULL, 1, 0);
DECLARE @Cat_TREE_BIN bigint = SCOPE_IDENTITY();
UPDATE dbo.QuestionCategories
SET [Path] = (SELECT [Path] FROM dbo.QuestionCategories WHERE Id=@Cat_TREE) + CAST(@Cat_TREE_BIN AS nvarchar(50)) + N','
WHERE Id=@Cat_TREE_BIN;

-- TREE 子类2：平衡树
INSERT INTO dbo.QuestionCategories
([Name],[Description],[ParentId],[QuestionBankId],[CourseId],[Level],[Path],[SortOrder],[Icon],[QuestionCount],
 [CreatedTime],[CreatedBy],[ModifiedTime],[ModifiedBy],[Code],[Cover],[DeletedTime],[Enable],[ExtendedProperties],[IsActive],[IsDeleted])
VALUES
(N'平衡树', N'AVL/红黑树等平衡机制', @Cat_TREE, @BankDSA, @CourseDSA, 2, N'', 520, N'avl', 0,
 @NowUtc, @CreatedBy, NULL, NULL, N'QC-DSA-TREE-AVL', N'/upload/qc/dsa-avl.jpg', NULL, 1, NULL, 1, 0);
DECLARE @Cat_TREE_AVL bigint = SCOPE_IDENTITY();
UPDATE dbo.QuestionCategories
SET [Path] = (SELECT [Path] FROM dbo.QuestionCategories WHERE Id=@Cat_TREE) + CAST(@Cat_TREE_AVL AS nvarchar(50)) + N','
WHERE Id=@Cat_TREE_AVL;

-- TREE 孙类：AVL 旋转
INSERT INTO dbo.QuestionCategories
([Name],[Description],[ParentId],[QuestionBankId],[CourseId],[Level],[Path],[SortOrder],[Icon],[QuestionCount],
 [CreatedTime],[CreatedBy],[ModifiedTime],[ModifiedBy],[Code],[Cover],[DeletedTime],[Enable],[ExtendedProperties],[IsActive],[IsDeleted])
VALUES
(N'AVL旋转', N'LL/LR/RR/RL 旋转实现', @Cat_TREE_AVL, @BankDSA, @CourseDSA, 3, N'', 530, N'rotate', 0,
 @NowUtc, @CreatedBy, NULL, NULL, N'QC-DSA-TREE-ROT', N'/upload/qc/dsa-rot.jpg', NULL, 1, NULL, 1, 0);
DECLARE @Cat_TREE_ROT bigint = SCOPE_IDENTITY();
UPDATE dbo.QuestionCategories
SET [Path] = (SELECT [Path] FROM dbo.QuestionCategories WHERE Id=@Cat_TREE_AVL) + CAST(@Cat_TREE_ROT AS nvarchar(50)) + N','
WHERE Id=@Cat_TREE_ROT;

-- Root 6: 图论
INSERT INTO dbo.QuestionCategories
([Name],[Description],[ParentId],[QuestionBankId],[CourseId],[Level],[Path],[SortOrder],[Icon],[QuestionCount],
 [CreatedTime],[CreatedBy],[ModifiedTime],[ModifiedBy],[Code],[Cover],[DeletedTime],[Enable],[ExtendedProperties],[IsActive],[IsDeleted])
VALUES
(N'图论', N'图的表示、遍历与最短路径', NULL, @BankDSA, @CourseDSA, 1, N'', 600, N'graph', 0,
 @NowUtc, @CreatedBy, NULL, NULL, N'QC-DSA-GRAPH', N'/upload/qc/dsa-graph.jpg', NULL, 1, NULL, 1, 0);
DECLARE @Cat_GRAPH bigint = SCOPE_IDENTITY();
UPDATE dbo.QuestionCategories SET [Path] = N',' + CAST(@Cat_GRAPH AS nvarchar(50)) + N',' WHERE Id=@Cat_GRAPH;

-- GRAPH 子类：最短路径
INSERT INTO dbo.QuestionCategories
([Name],[Description],[ParentId],[QuestionBankId],[CourseId],[Level],[Path],[SortOrder],[Icon],[QuestionCount],
 [CreatedTime],[CreatedBy],[ModifiedTime],[ModifiedBy],[Code],[Cover],[DeletedTime],[Enable],[ExtendedProperties],[IsActive],[IsDeleted])
VALUES
(N'最短路径', N'Dijkstra/Bellman-Ford 等', @Cat_GRAPH, @BankDSA, @CourseDSA, 2, N'', 610, N'shortest', 0,
 @NowUtc, @CreatedBy, NULL, NULL, N'QC-DSA-GSP', N'/upload/qc/dsa-sp.jpg', NULL, 1, NULL, 1, 0);
DECLARE @Cat_GRAPH_SP bigint = SCOPE_IDENTITY();
UPDATE dbo.QuestionCategories
SET [Path] = (SELECT [Path] FROM dbo.QuestionCategories WHERE Id=@Cat_GRAPH) + CAST(@Cat_GRAPH_SP AS nvarchar(50)) + N','
WHERE Id=@Cat_GRAPH_SP;

-- 共 20 条插入完成
GO

USE [EDUA];
GO

/* ================== 题目分类（QuestionCategories）测试数据 ==================
   说明：
   - 显式指定主键 Id（3001~3006），便于 Questions 关联 CategoryId。
   - 顶级分类 Level=1；Path 可选，此处按 "/<Id>/" 生成；QuestionCount 为预估值。
   - QuestionBankId 请确保已存在（示例使用 1001/1002/1003）；CourseId 允许 NULL，这里按课程示例附上 1001/1002/1003。
*/
SET IDENTITY_INSERT [dbo].[QuestionCategories] ON;

INSERT INTO [dbo].[QuestionCategories]
([Id],[Name],[Description],[ParentId],[QuestionBankId],[CourseId],[Level],[Path],[SortOrder],[Icon],[QuestionCount],[CreatedTime],[CreatedBy],[ModifiedTime],[ModifiedBy])
VALUES
(3001, N'操作系统基础',    N'进程/线程/内存/文件/设备等基础概念',              NULL, 1001, 1001, 1, N'/3001/', 100, N'icon-os',        8,  SYSUTCDATETIME(), N'seed', NULL, NULL),
(3002, N'计算机网络基础', N'OSI/TCP-IP分层、IP、路由、HTTP/TLS等',             NULL, 1001, 1001, 1, N'/3002/', 110, N'icon-network',   7,  SYSUTCDATETIME(), N'seed', NULL, NULL),
(3003, N'数据结构',       N'线性表、栈队列、树、图、哈希等',                    NULL, 1002, 1002, 1, N'/3003/', 120, N'icon-ds',        7,  SYSUTCDATETIME(), N'seed', NULL, NULL),
(3004, N'算法',           N'排序、查找、递归、动态规划、贪心等',                 NULL, 1002, 1002, 1, N'/3004/', 130, N'icon-alg',       8,  SYSUTCDATETIME(), N'seed', NULL, NULL),
(3005, N'微积分基础',     N'极限、导数与微分、积分、级数与应用',                  NULL, 1003, 1003, 1, N'/3005/', 140, N'icon-calculus',  6,  SYSUTCDATETIME(), N'seed', NULL, NULL),
(3006, N'线性代数基础',   N'向量、矩阵、行列式、特征值/向量、相似对角化等',       NULL, 1003, 1003, 1, N'/3006/', 150, N'icon-linear',    6,  SYSUTCDATETIME(), N'seed', NULL, NULL);

SET IDENTITY_INSERT [dbo].[QuestionCategories] OFF;
GO

/* ================== 题目（Questions）测试数据（30条） ==================
   说明：
   - 不指定 Id，使用自增主键。
   - Type: 1单选 2多选 3判断 4填空 5简答
   - Difficulty: 1入门 2基础 3中等 4较难 5困难
   - CategoryId: 关联上面插入的 3001~3006
   - CourseId: 示例取 1001/1002/1003（请确保存在）
   - Options/Explanation 为 TEXT 列，使用 ASCII/或为 NULL，避免 NVARCHAR→TEXT 编码问题
*/

INSERT INTO [dbo].[Questions]
([Type],[Title],[Content],[Options],[Answer],[Explanation],[Difficulty],[Score],[CategoryId],[CourseId],[IsVisible],[IsActive],[SortOrder],[Tags],[UsageCount],[CorrectRate],[CreatedTime],[CreatedBy],[ModifiedTime],[ModifiedBy])
VALUES
-- 操作系统基础（3001，课程1001）
(1, N'进程与线程的主要区别是？', N'关于进程与线程，下列说法正确的是：', '{"A":"进程是资源分配单位","B":"线程是CPU调度单位","C":"进程间地址空间隔离","D":"线程共享进程资源"}', N'A,B,C,D', NULL, 2, 2.00, 3001, 1001, 1, 1, 100, N'操作系统,进程,线程', 0, 0.0000, SYSUTCDATETIME(), N'seed', NULL, NULL),
(3, N'用户态与内核态', N'操作系统将 CPU 特权级分为用户态与内核态。对或错？', NULL, N'对', NULL, 1, 1.00, 3001, 1001, 1, 1, 110, N'内核态,用户态', 0, 0.0000, SYSUTCDATETIME(), N'seed', NULL, NULL),
(1, N'内存管理-分页', N'分页存储管理中，地址转换依赖于：', '{"A":"页表","B":"段表","C":"快表(TLB)","D":"重定位寄存器"}', N'A,C', NULL, 2, 2.00, 3001, 1001, 1, 1, 120, N'内存,分页,TLB', 0, 0.0000, SYSUTCDATETIME(), N'seed', NULL, NULL),
(4, N'文件系统基本单位', N'Unix 类系统中文件的最小逻辑存储单位是（填写术语）', NULL, N'块', NULL, 2, 2.00, 3001, 1001, 1, 1, 130, N'文件系统,块', 0, 0.0000, SYSUTCDATETIME(), N'seed', NULL, NULL),
(5, N'死锁产生条件简述', N'请简述死锁产生的必要条件。', NULL, N'互斥、占有且等待、不可抢占、循环等待', NULL, 3, 3.00, 3001, 1001, 1, 1, 140, N'死锁,银行家算法', 0, 0.0000, SYSUTCDATETIME(), N'seed', NULL, NULL),

-- 计算机网络基础（3002，课程1001）
(1, N'OSI 七层模型', N'OSI 七层模型自下而上依次为：', '{"A":"物数网传会表应","B":"物数网传会表应(正确)","C":"物理-数据链路-网络-传输-会话-表示-应用","D":"以上说法都不对"}', N'C', NULL, 1, 1.00, 3002, 1001, 1, 1, 150, N'OSI,模型', 0, 0.0000, SYSUTCDATETIME(), N'seed', NULL, NULL),
(3, N'TCP 与 UDP', N'TCP 为面向连接，UDP 为无连接。', NULL, N'对', NULL, 1, 1.00, 3002, 1001, 1, 1, 160, N'TCP,UDP', 0, 0.0000, SYSUTCDATETIME(), N'seed', NULL, NULL),
(2, N'HTTP 状态码', N'以下哪些属于 4xx 客户端错误？', '{"A":"200","B":"301","C":"404","D":"403"}', N'C,D', NULL, 2, 2.00, 3002, 1001, 1, 1, 170, N'HTTP,状态码', 0, 0.0000, SYSUTCDATETIME(), N'seed', NULL, NULL),
(1, N'IP 地址分类', N'以下属于私有地址的是：', '{"A":"10.0.0.0/8","B":"172.16.0.0/12","C":"192.168.0.0/16","D":"8.8.8.0/24"}', N'A,B,C', NULL, 2, 2.00, 3002, 1001, 1, 1, 180, N'IP,私有地址', 0, 0.0000, SYSUTCDATETIME(), N'seed', NULL, NULL),

-- 数据结构（3003，课程1002）
(1, N'栈与队列', N'下列关于栈与队列描述正确的是：', '{"A":"栈先入后出","B":"队列先入先出","C":"队列只能从队尾出","D":"栈只能从栈底入"}', N'A,B', NULL, 1, 1.00, 3003, 1002, 1, 1, 100, N'栈,队列', 0, 0.0000, SYSUTCDATETIME(), N'seed', NULL, NULL),
(3, N'哈希冲突', N'常见的哈希冲突解决策略包括开放定址与链地址。', NULL, N'对', NULL, 2, 2.00, 3003, 1002, 1, 1, 110, N'哈希,冲突', 0, 0.0000, SYSUTCDATETIME(), N'seed', NULL, NULL),
(4, N'二叉树遍历', N'给定一棵二叉树，若已知中序与先序序列，则可唯一确定二叉树结构（填“对/错”）', NULL, N'对', NULL, 3, 3.00, 3003, 1002, 1, 1, 120, N'二叉树,遍历', 0, 0.0000, SYSUTCDATETIME(), N'seed', NULL, NULL),
(5, N'图的最短路', N'请简述 Dijkstra 与 Bellman-Ford 的主要差异与适用场景。', NULL, N'单源最短路；前者边权非负，后者允许负权且可检出负环', NULL, 4, 4.00, 3003, 1002, 1, 1, 130, N'最短路,图', 0, 0.0000, SYSUTCDATETIME(), N'seed', NULL, NULL),

-- 算法（3004，课程1002）
(2, N'排序算法稳定性', N'以下稳定的排序算法是：', '{"A":"冒泡排序","B":"选择排序","C":"插入排序","D":"归并排序"}', N'A,C,D', NULL, 2, 2.00, 3004, 1002, 1, 1, 140, N'排序,稳定性', 0, 0.0000, SYSUTCDATETIME(), N'seed', NULL, NULL),
(1, N'时间复杂度', N'二分查找的时间复杂度为：', '{"A":"O(1)","B":"O(log n)","C":"O(n)","D":"O(n log n)"}', N'B', NULL, 1, 1.00, 3004, 1002, 1, 1, 150, N'二分查找,复杂度', 0, 0.0000, SYSUTCDATETIME(), N'seed', NULL, NULL),
(4, N'动态规划关键思想', N'动态规划的关键在于最优子结构与重叠子问题。对或错？', NULL, N'对', NULL, 3, 3.00, 3004, 1002, 1, 1, 160, N'DP,最优子结构', 0, 0.0000, SYSUTCDATETIME(), N'seed', NULL, NULL),
(5, N'贪心与 DP 的差异', N'请举例说明何时应使用贪心，何时应使用动态规划。', NULL, N'贪心用于局部最优能推出全局最优场景；否则考虑 DP', NULL, 3, 3.00, 3004, 1002, 1, 1, 170, N'贪心,DP', 0, 0.0000, SYSUTCDATETIME(), N'seed', NULL, NULL),

-- 微积分基础（3005，课程1003）
(1, N'极限定义', N'函数极限的 ε-δ 定义表述正确的是：', '{"A":"任意ε>0存在δ>0使|x-a|<δ→|f(x)-L|<ε","B":"相反","C":"与导数定义相同","D":"以上都不对"}', N'A', NULL, 2, 2.00, 3005, 1003, 1, 1, 100, N'极限,ε-δ', 0, 0.0000, SYSUTCDATETIME(), N'seed', NULL, NULL),
(2, N'导数几何意义', N'导数在几何上表示曲线在该点的切线斜率。', NULL, N'对', NULL, 1, 1.00, 3005, 1003, 1, 1, 110, N'导数,几何意义', 0, 0.0000, SYSUTCDATETIME(), N'seed', NULL, NULL),
(4, N'不定积分与原函数', N'不定积分与原函数的关系为（填空）', NULL, N'不定积分是原函数的全体', NULL, 2, 2.00, 3005, 1003, 1, 1, 120, N'积分,原函数', 0, 0.0000, SYSUTCDATETIME(), N'seed', NULL, NULL),
(5, N'泰勒展开应用', N'请简述泰勒级数在近似计算中的应用，并举一例。', NULL, N'以多项式逼近函数，如 e^x≈1+x+x^2/2!+…', NULL, 3, 3.00, 3005, 1003, 1, 1, 130, N'泰勒级数,近似', 0, 0.0000, SYSUTCDATETIME(), N'seed', NULL, NULL),

-- 线性代数基础（3006，课程1003）
(1, N'行列式性质', N'下列关于行列式的叙述正确的是：', '{"A":"互换两行行列式变号","B":"某行同乘k行列式同乘k","C":"两行成比例则行列式为0","D":"对角矩阵行列式为对角元乘积"}', N'A,B,C,D', NULL, 2, 2.00, 3006, 1003, 1, 1, 140, N'行列式,性质', 0, 0.0000, SYSUTCDATETIME(), N'seed', NULL, NULL),
(3, N'向量线性无关', N'若向量组仅有零解则线性无关。', NULL, N'对', NULL, 2, 2.00, 3006, 1003, 1, 1, 150, N'线性无关,秩', 0, 0.0000, SYSUTCDATETIME(), N'seed', NULL, NULL),
(4, N'特征值与相似对角化', N'若矩阵可相似对角化，则必存在一组线性无关特征向量基。', NULL, N'对', NULL, 3, 3.00, 3006, 1003, 1, 1, 160, N'特征值,对角化', 0, 0.0000, SYSUTCDATETIME(), N'seed', NULL, NULL),
(5, N'最小二乘法思想', N'简述最小二乘法在线性回归中的几何意义。', NULL, N'将样本点正交投影到列空间，残差最小', NULL, 4, 4.00, 3006, 1003, 1, 1, 170, N'最小二乘,回归', 0, 0.0000, SYSUTCDATETIME(), N'seed', NULL, NULL),

-- 更多（补足到30条）
(2, N'分页/分段/段页式', N'下列存储管理机制与其特点匹配正确的是：', '{"A":"分页-离散分配","B":"分段-按逻辑模块","C":"段页式-二级转换","D":"分页-外部碎片多"}', N'A,B,C', NULL, 2, 2.00, 3001, 1001, 1, 1, 190, N'分页,分段,段页式', 0, 0.0000, SYSUTCDATETIME(), N'seed', NULL, NULL),
(3, N'三次握手/四次挥手', N'TCP 采用三次握手建立连接，四次挥手释放连接。', NULL, N'对', NULL, 1, 1.00, 3002, 1001, 1, 1, 200, N'TCP,握手,挥手', 0, 0.0000, SYSUTCDATETIME(), N'seed', NULL, NULL),
(1, N'哈夫曼编码', N'哈夫曼编码属于：', '{"A":"前缀码","B":"定长码","C":"变长码","D":"最优前缀码"}', N'A,C,D', NULL, 3, 3.00, 3004, 1002, 1, 1, 210, N'编码,哈夫曼', 0, 0.0000, SYSUTCDATETIME(), N'seed', NULL, NULL),
(4, N'牛顿迭代法', N'牛顿迭代法可用于近似求解非线性方程零点（对/错）', NULL, N'对', NULL, 3, 3.00, 3005, 1003, 1, 1, 220, N'牛顿迭代,数值', 0, 0.0000, SYSUTCDATETIME(), N'seed', NULL, NULL),
(5, N'奇异值分解应用', N'简述 SVD 在降维或推荐系统中的应用。', NULL, N'保留主成分/潜因子分解以降维或预测评分', NULL, 4, 4.00, 3006, 1003, 1, 1, 230, N'SVD,降维,推荐', 0, 0.0000, SYSUTCDATETIME(), N'seed', NULL, NULL);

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


-- 说明：
-- 1) 显式指定主键 Id，便于设置层级 ParentId/Path；使用 IDENTITY_INSERT。
-- 2) 顶级分类：Level=1，Path="/<Id>/"
--    子级分类：Level=2，Path="/<ParentId>/<Id>/"
-- 3) TEXT 列 ExtendedProperties 统一置为 NULL，避免类型兼容问题。
-- 4) 如库中已有同名/同Id数据，请先清理或调整 Id 段。

SET IDENTITY_INSERT [dbo].[CourseCategory] ON;

INSERT INTO [dbo].[CourseCategory]
([Id],[Color],[ShowInNav],[CourseCount],[Remark],[CreatedTime],[CreatedBy],[ModifiedTime],[ModifiedBy],[IsDeleted],[DeletedTime],
 [Name],[Code],[Description],[ParentId],[Level],[Path],[Icon],[Cover],[Enable],[SortOrder],[ExtendedProperties])
VALUES
-- 顶级分类（10条）
(2001, N'#2E86C1', 1, 0, NULL, SYSUTCDATETIME(), N'seed', NULL, NULL, 0, NULL,
 N'计算机类', N'CS', N'计算机相关课程大类', NULL, 1, N'/2001/', N'icon-computer', N'/upload/course-category/cs.jpg', 1, 100, NULL),

(2002, N'#27AE60', 1, 0, NULL, SYSUTCDATETIME(), N'seed', NULL, NULL, 0, NULL,
 N'数学类', N'MATH', N'数学相关课程大类', NULL, 1, N'/2002/', N'icon-math', N'/upload/course-category/math.jpg', 1, 110, NULL),

(2003, N'#8E44AD', 1, 0, NULL, SYSUTCDATETIME(), N'seed', NULL, NULL, 0, NULL,
 N'物理类', N'PHYS', N'物理相关课程大类', NULL, 1, N'/2003/', N'icon-physics', N'/upload/course-category/physics.jpg', 1, 120, NULL),

(2004, N'#E67E22', 1, 0, NULL, SYSUTCDATETIME(), N'seed', NULL, NULL, 0, NULL,
 N'化学类', N'CHEM', N'化学相关课程大类', NULL, 1, N'/2004/', N'icon-chem', N'/upload/course-category/chem.jpg', 1, 130, NULL),

(2005, N'#16A085', 1, 0, NULL, SYSUTCDATETIME(), N'seed', NULL, NULL, 0, NULL,
 N'外语类', N'LANG', N'外语与语言能力相关课程', NULL, 1, N'/2005/', N'icon-language', N'/upload/course-category/lang.jpg', 1, 140, NULL),

(2006, N'#C0392B', 1, 0, NULL, SYSUTCDATETIME(), N'seed', NULL, NULL, 0, NULL,
 N'经济与管理类', N'ECONMGMT', N'经济学与管理学相关课程', NULL, 1, N'/2006/', N'icon-econ', N'/upload/course-category/econ.jpg', 1, 150, NULL),

(2007, N'#34495E', 1, 0, NULL, SYSUTCDATETIME(), N'seed', NULL, NULL, 0, NULL,
 N'电子与电气类', N'EE', N'电子信息与电气工程相关课程', NULL, 1, N'/2007/', N'icon-ee', N'/upload/course-category/ee.jpg', 1, 160, NULL),

(2008, N'#7F8C8D', 1, 0, NULL, SYSUTCDATETIME(), N'seed', NULL, NULL, 0, NULL,
 N'机械与制造类', N'MECH', N'机械工程与制造相关课程', NULL, 1, N'/2008/', N'icon-mech', N'/upload/course-category/mech.jpg', 1, 170, NULL),

(2009, N'#9B59B6', 1, 0, NULL, SYSUTCDATETIME(), N'seed', NULL, NULL, 0, NULL,
 N'土木与建筑类', N'CIVIL', N'土木工程与建筑相关课程', NULL, 1, N'/2009/', N'icon-civil', N'/upload/course-category/civil.jpg', 1, 180, NULL),

(2010, N'#D35400', 1, 0, NULL, SYSUTCDATETIME(), N'seed', NULL, NULL, 0, NULL,
 N'教育与心理类', N'EDUPSY', N'教育学与心理学相关课程', NULL, 1, N'/2010/', N'icon-edu', N'/upload/course-category/edu.jpg', 1, 190, NULL),

-- 子级分类（15条）
(2011, N'#5DADE2', 1, 0, NULL, SYSUTCDATETIME(), N'seed', NULL, NULL, 0, NULL,
 N'程序设计', N'CS-PROG', N'程序设计与编程基础', 2001, 2, N'/2001/2011/', N'icon-code', N'/upload/course-category/cs-prog.jpg', 1, 200, NULL),

(2012, N'#48C9B0', 1, 0, NULL, SYSUTCDATETIME(), N'seed', NULL, NULL, 0, NULL,
 N'数据结构', N'CS-DS', N'数据结构与算法基础', 2001, 2, N'/2001/2012/', N'icon-struct', N'/upload/course-category/cs-ds.jpg', 1, 210, NULL),

(2013, N'#85C1E9', 1, 0, NULL, SYSUTCDATETIME(), N'seed', NULL, NULL, 0, NULL,
 N'操作系统', N'CS-OS', N'操作系统原理与实践', 2001, 2, N'/2001/2013/', N'icon-os', N'/upload/course-category/cs-os.jpg', 1, 220, NULL),

(2014, N'#2ECC71', 1, 0, NULL, SYSUTCDATETIME(), N'seed', NULL, NULL, 0, NULL,
 N'高等数学', N'MATH-CAL', N'微积分相关课程', 2002, 2, N'/2002/2014/', N'icon-calc', N'/upload/course-category/math-cal.jpg', 1, 230, NULL),

(2015, N'#58D68D', 1, 0, NULL, SYSUTCDATETIME(), N'seed', NULL, NULL, 0, NULL,
 N'线性代数', N'MATH-LA', N'矩阵与线性空间', 2002, 2, N'/2002/2015/', N'icon-la', N'/upload/course-category/math-la.jpg', 1, 240, NULL),

(2016, N'#52BE80', 1, 0, NULL, SYSUTCDATETIME(), N'seed', NULL, NULL, 0, NULL,
 N'概率统计', N'MATH-PS', N'概率论与数理统计', 2002, 2, N'/2002/2016/', N'icon-stat', N'/upload/course-category/math-ps.jpg', 1, 250, NULL),

(2017, N'#9B59B6', 1, 0, NULL, SYSUTCDATETIME(), N'seed', NULL, NULL, 0, NULL,
 N'力学', N'PHYS-MECH', N'经典力学基础', 2003, 2, N'/2003/2017/', N'icon-mechanics', N'/upload/course-category/phys-mech.jpg', 1, 260, NULL),

(2018, N'#8E44AD', 1, 0, NULL, SYSUTCDATETIME(), N'seed', NULL, NULL, 0, NULL,
 N'电磁学', N'PHYS-EM', N'电磁学基础', 2003, 2, N'/2003/2018/', N'icon-em', N'/upload/course-category/phys-em.jpg', 1, 270, NULL),

(2019, N'#E59866', 1, 0, NULL, SYSUTCDATETIME(), N'seed', NULL, NULL, 0, NULL,
 N'大学化学', N'CHEM-UNI', N'无机/有机/电化学', 2004, 2, N'/2004/2019/', N'icon-chemistry', N'/upload/course-category/chem-uni.jpg', 1, 280, NULL),

(2020, N'#1ABC9C', 1, 0, NULL, SYSUTCDATETIME(), N'seed', NULL, NULL, 0, NULL,
 N'大学英语', N'LANG-UNI', N'大学英语基础能力', 2005, 2, N'/2005/2020/', N'icon-english', N'/upload/course-category/lang-uni.jpg', 1, 290, NULL),

(2021, N'#17A589', 1, 0, NULL, SYSUTCDATETIME(), N'seed', NULL, NULL, 0, NULL,
 N'英语四/六级', N'LANG-CET', N'CET-4/6 备考', 2005, 2, N'/2005/2021/', N'icon-cet', N'/upload/course-category/lang-cet.jpg', 1, 300, NULL),

(2022, N'#E74C3C', 1, 0, NULL, SYSUTCDATETIME(), N'seed', NULL, NULL, 0, NULL,
 N'微观经济学', N'ECON-MICRO', N'微观经济学原理', 2006, 2, N'/2006/2022/', N'icon-micro', N'/upload/course-category/econ-micro.jpg', 1, 310, NULL),

(2023, N'#C0392B', 1, 0, NULL, SYSUTCDATETIME(), N'seed', NULL, NULL, 0, NULL,
 N'管理学', N'MGMT', N'管理学原理与实务', 2006, 2, N'/2006/2023/', N'icon-mgmt', N'/upload/course-category/mgmt.jpg', 1, 320, NULL),

(2024, N'#2C3E50', 1, 0, NULL, SYSUTCDATETIME(), N'seed', NULL, NULL, 0, NULL,
 N'电路分析', N'EE-CIR', N'电路基本定律与分析', 2007, 2, N'/2007/2024/', N'icon-circuit', N'/upload/course-category/ee-cir.jpg', 1, 330, NULL),

(2025, N'#7F8C8D', 1, 0, NULL, SYSUTCDATETIME(), N'seed', NULL, NULL, 0, NULL,
 N'机械制图', N'MECH-DRAW', N'机械制图规范与CAD', 2008, 2, N'/2008/2025/', N'icon-drawing', N'/upload/course-category/mech-draw.jpg', 1, 340, NULL);

SET IDENTITY_INSERT [dbo].[CourseCategory] OFF;

-- 添加章节测试数据
SET IDENTITY_INSERT [dbo].[Chapters] ON;

INSERT INTO [dbo].[Chapters] (
    [Id],[CourseId],[IsDirectory],[IsRequired],[IsActive],[EstimatedMinutes],[DifficultyLevel],
    [CreatedTime],[CreatedBy],[ModifiedTime],[ModifiedBy],[IsDeleted],[DeletedTime],
    [Name],[Code],[Description],[ParentId],[Level],[Path],[Icon],[Cover],[Enable],[SortOrder],[ExtendedProperties]
)
VALUES
-- 根章节（Level=1）
(50001,1001,1,1,1,0,NULL,SYSUTCDATETIME(),N'seed',NULL,NULL,0,NULL,
 N'第1章 绪论',N'CH-1001-01',N'课程简介与学习指南',NULL,1,N',50001,',NULL,NULL,1,10,NULL),
(50002,1001,1,1,1,0,NULL,SYSUTCDATETIME(),N'seed',NULL,NULL,0,NULL,
 N'第2章 计算机组成基础',N'CH-1001-02',N'硬件组成与基本原理',NULL,1,N',50002,',NULL,NULL,1,20,NULL),
(50003,1001,1,1,1,0,NULL,SYSUTCDATETIME(),N'seed',NULL,NULL,0,NULL,
 N'第3章 操作系统入门',N'CH-1001-03',N'操作系统基本概念与功能',NULL,1,N',50003,',NULL,NULL,1,30,NULL),
(50004,1001,1,1,1,0,NULL,SYSUTCDATETIME(),N'seed',NULL,NULL,0,NULL,
 N'第4章 计算机网络基础',N'CH-1001-04',N'网络分层模型与基础协议',NULL,1,N',50004,',NULL,NULL,1,40,NULL),
(50005,1001,1,1,1,0,NULL,SYSUTCDATETIME(),N'seed',NULL,NULL,0,NULL,
 N'第5章 办公应用基础',N'CH-1001-05',N'常用办公软件与文档协作',NULL,1,N',50005,',NULL,NULL,1,50,NULL),

-- 第1章子章节（Level=2）
(50101,1001,0,1,1,45,1,SYSUTCDATETIME(),N'seed',NULL,NULL,0,NULL,
 N'1.1 课程导学',N'CH-1001-01-01',N'课程结构与学习方法',50001,2,N',50001,50101,',NULL,NULL,1,11,NULL),
(50102,1001,0,1,1,50,1,SYSUTCDATETIME(),N'seed',NULL,NULL,0,NULL,
 N'1.2 学习环境准备',N'CH-1001-01-02',N'开发与学习环境搭建',50001,2,N',50001,50102,',NULL,NULL,1,12,NULL),
(50103,1001,0,1,1,35,1,SYSUTCDATETIME(),N'seed',NULL,NULL,0,NULL,
 N'1.3 基本术语',N'CH-1001-01-03',N'计算机基础术语梳理',50001,2,N',50001,50103,',NULL,NULL,1,13,NULL),

-- 第2章子章节（Level=2）
(50201,1001,0,1,1,60,2,SYSUTCDATETIME(),N'seed',NULL,NULL,0,NULL,
 N'2.1 计算机硬件组成',N'CH-1001-02-01',N'CPU、内存、存储与外设概览',50002,2,N',50002,50201,',NULL,NULL,1,21,NULL),
(50202,1001,0,1,1,55,2,SYSUTCDATETIME(),N'seed',NULL,NULL,0,NULL,
 N'2.2 指令与数据',N'CH-1001-02-02',N'指令系统与数据表达',50002,2,N',50002,50202,',NULL,NULL,1,22,NULL),
(50203,1001,0,1,1,50,2,SYSUTCDATETIME(),N'seed',NULL,NULL,0,NULL,
 N'2.3 存储层次结构',N'CH-1001-02-03',N'缓存、主存与外存',50002,2,N',50002,50203,',NULL,NULL,1,23,NULL),

-- 第3章子章节（Level=2）
(50301,1001,0,1,1,45,2,SYSUTCDATETIME(),N'seed',NULL,NULL,0,NULL,
 N'3.1 进程与线程',N'CH-1001-03-01',N'并发基本概念',50003,2,N',50003,50301,',NULL,NULL,1,31,NULL),
(50302,1001,0,1,1,50,2,SYSUTCDATETIME(),N'seed',NULL,NULL,0,NULL,
 N'3.2 内存管理',N'CH-1001-03-02',N'分段、分页与虚拟内存',50003,2,N',50003,50302,',NULL,NULL,1,32,NULL),
(50303,1001,0,1,1,40,2,SYSUTCDATETIME(),N'seed',NULL,NULL,0,NULL,
 N'3.3 文件与I/O',N'CH-1001-03-03',N'文件系统与设备管理',50003,2,N',50003,50303,',NULL,NULL,1,33,NULL),

-- 第4章子章节（Level=2）
(50401,1001,0,1,1,55,3,SYSUTCDATETIME(),N'seed',NULL,NULL,0,NULL,
 N'4.1 网络分层模型',N'CH-1001-04-01',N'OSI与TCP/IP模型',50004,2,N',50004,50401,',NULL,NULL,1,41,NULL),
(50402,1001,0,1,1,50,3,SYSUTCDATETIME(),N'seed',NULL,NULL,0,NULL,
 N'4.2 常见网络协议',N'CH-1001-04-02',N'IP、TCP、UDP、HTTP 概览',50004,2,N',50004,50402,',NULL,NULL,1,42,NULL),
(50403,1001,0,1,1,45,3,SYSUTCDATETIME(),N'seed',NULL,NULL,0,NULL,
 N'4.3 局域网与互联网',N'CH-1001-04-03',N'交换、路由与基本组网',50004,2,N',50004,50403,',NULL,NULL,1,43,NULL),

-- 第5章子章节（Level=2）
(50501,1001,0,1,1,40,1,SYSUTCDATETIME(),N'seed',NULL,NULL,0,NULL,
 N'5.1 文档编辑',N'CH-1001-05-01',N'文字处理与排版技巧',50005,2,N',50005,50501,',NULL,NULL,1,51,NULL),
(50502,1001,0,1,1,40,1,SYSUTCDATETIME(),N'seed',NULL,NULL,0,NULL,
 N'5.2 表格与数据',N'CH-1001-05-02',N'数据录入、函数与图表',50005,2,N',50005,50502,',NULL,NULL,1,52,NULL),
(50503,1001,0,1,1,35,1,SYSUTCDATETIME(),N'seed',NULL,NULL,0,NULL,
 N'5.3 演示与协作',N'CH-1001-05-03',N'幻灯片与在线协同',50005,2,N',50005,50503,',NULL,NULL,1,53,NULL);

SET IDENTITY_INSERT [dbo].[Chapters] OFF;

-- 章节内容测试数据

USE [EDUA];
GO

TRUNCATE TABLE [Contents]

SET IDENTITY_INSERT [dbo].[Contents] ON;

-- 50101
INSERT INTO [dbo].[Contents]
(
    [Id],
    [ChapterId],
    [ContentType],
    [Title],
    [Description],
    [ContentData],
    [Attachment],
    [Video],
    [ResourceUrl],
    [SortOrder],
    [IsOptional],
    [IsActive],
    [EstimatedMinutes],
    [DifficultyLevel],
    [CompletionCriteria],
    [TotalScore],
    [PassScore],
    [ScorePoints],
    [ContentId],
    [CreatedTime],
    [CreatedBy],
    [ModifiedTime],
    [ModifiedBy]
)
VALUES
(60001, 50101, 2, N'1.1 导学·文档', N'课程导学文档说明', N'导学文档内容示例……', NULL, NULL, NULL, 1, 0, 1, 30, 1, NULL, NULL, NULL, NULL,
 NULL, SYSUTCDATETIME(), N'seed', NULL, NULL);

INSERT INTO [dbo].[Contents]
(
    [Id],
    [ChapterId],
    [ContentType],
    [Title],
    [Description],
    [ContentData],
    [Attachment],
    [Video],
    [ResourceUrl],
    [SortOrder],
    [IsOptional],
    [IsActive],
    [EstimatedMinutes],
    [DifficultyLevel],
    [CompletionCriteria],
    [TotalScore],
    [PassScore],
    [ScorePoints],
    [ContentId],
    [CreatedTime],
    [CreatedBy],
    [ModifiedTime],
    [ModifiedBy]
)
VALUES
(60002, 50101, 11, N'1.1 导学·实训任务', N'完成导学相关操作练习', NULL, NULL, NULL, N'https://example.com/task/CH-1001-01-01', 2, 0, 1,
 45 , 2, N'{"type":"submit","rules":["complete_all_steps"]}', 100.00, 60.00, NULL, NULL,  SYSUTCDATETIME(),
 N'seed', NULL, NULL);

-- 50102
INSERT INTO [dbo].[Contents]
(
    [Id],
    [ChapterId],
    [ContentType],
    [Title],
    [Description],
    [ContentData],
    [Attachment],
    [Video],
    [ResourceUrl],
    [SortOrder],
    [IsOptional],
    [IsActive],
    [EstimatedMinutes],
    [DifficultyLevel],
    [CompletionCriteria],
    [TotalScore],
    [PassScore],
    [ScorePoints],
    [ContentId],
    [CreatedTime],
    [CreatedBy],
    [ModifiedTime],
    [ModifiedBy]
)
VALUES
(60003, 50102, 2, N'1.2 环境准备·文档', N'学习环境搭建指南', N'环境搭建步骤与截图……', NULL, NULL, NULL, 1, 0, 1, 35, 1, NULL, NULL, NULL,
 NULL, NULL, SYSUTCDATETIME(), N'seed', NULL, NULL);

INSERT INTO [dbo].[Contents]
(
    [Id],
    [ChapterId],
    [ContentType],
    [Title],
    [Description],
    [ContentData],
    [Attachment],
    [Video],
    [ResourceUrl],
    [SortOrder],
    [IsOptional],
    [IsActive],
    [EstimatedMinutes],
    [DifficultyLevel],
    [CompletionCriteria],
    [TotalScore],
    [PassScore],
    [ScorePoints],
    [ContentId],
    [CreatedTime],
    [CreatedBy],
    [ModifiedTime],
    [ModifiedBy]
)
VALUES
(60004, 50102, 11, N'1.2 环境准备·实训任务', N'按步骤完成环境搭建与验证', NULL, NULL, NULL, N'https://example.com/task/CH-1001-01-02', 2,
 0  , 1, 50, 2, N'{"type":"checklist","rules":["install_ok","run_demo"]}', 100.00, 60.00, NULL, NULL, 
 SYSUTCDATETIME(), N'seed', NULL, NULL);

-- 50103
INSERT INTO [dbo].[Contents]
(
    [Id],
    [ChapterId],
    [ContentType],
    [Title],
    [Description],
    [ContentData],
    [Attachment],
    [Video],
    [ResourceUrl],
    [SortOrder],
    [IsOptional],
    [IsActive],
    [EstimatedMinutes],
    [DifficultyLevel],
    [CompletionCriteria],
    [TotalScore],
    [PassScore],
    [ScorePoints],
    [ContentId],
    
    [CreatedTime],
    [CreatedBy],
    [ModifiedTime],
    [ModifiedBy]
)
VALUES
(60005, 50103, 2, N'1.3 基本术语·文档', N'基础术语清单', N'CPU/内存/存储等术语解释……', NULL, NULL, NULL, 1, 0, 1, 25, 1, NULL, NULL, NULL,
 NULL, NULL, SYSUTCDATETIME(), N'seed', NULL, NULL);

INSERT INTO [dbo].[Contents]
(
    [Id],
    [ChapterId],
    [ContentType],
    [Title],
    [Description],
    [ContentData],
    [Attachment],
    [Video],
    [ResourceUrl],
    [SortOrder],
    [IsOptional],
    [IsActive],
    [EstimatedMinutes],
    [DifficultyLevel],
    [CompletionCriteria],
    [TotalScore],
    [PassScore],
    [ScorePoints],
    [ContentId],
    
    [CreatedTime],
    [CreatedBy],
    [ModifiedTime],
    [ModifiedBy]
)
VALUES
(60006, 50103, 11, N'1.3 基本术语·实训任务', N'术语配对与概念辨析练习', NULL, NULL, NULL, N'https://example.com/task/CH-1001-01-03', 2, 0,
 1  , 40, 2, N'{"type":"quiz","rules":["score>=60"]}', 100.00, 60.00, NULL, NULL,  SYSUTCDATETIME(), N'seed',
 NULL, NULL);

-- 50201
INSERT INTO [dbo].[Contents]
(
    [Id],
    [ChapterId],
    [ContentType],
    [Title],
    [Description],
    [ContentData],
    [Attachment],
    [Video],
    [ResourceUrl],
    [SortOrder],
    [IsOptional],
    [IsActive],
    [EstimatedMinutes],
    [DifficultyLevel],
    [CompletionCriteria],
    [TotalScore],
    [PassScore],
    [ScorePoints],
    [ContentId],
    
    [CreatedTime],
    [CreatedBy],
    [ModifiedTime],
    [ModifiedBy]
)
VALUES
(60007, 50201, 2, N'2.1 硬件组成·文档', N'硬件结构综述', N'CPU、内存、外设结构与协作……', NULL, NULL, NULL, 1, 0, 1, 40, 2, NULL, NULL, NULL,
 NULL, NULL, SYSUTCDATETIME(), N'seed', NULL, NULL);

INSERT INTO [dbo].[Contents]
(
    [Id],
    [ChapterId],
    [ContentType],
    [Title],
    [Description],
    [ContentData],
    [Attachment],
    [Video],
    [ResourceUrl],
    [SortOrder],
    [IsOptional],
    [IsActive],
    [EstimatedMinutes],
    [DifficultyLevel],
    [CompletionCriteria],
    [TotalScore],
    [PassScore],
    [ScorePoints],
    [ContentId],
    
    [CreatedTime],
    [CreatedBy],
    [ModifiedTime],
    [ModifiedBy]
)
VALUES
(60008, 50201, 11, N'2.1 硬件组成·实训任务', N'组装与识别硬件部件', NULL, NULL, NULL, N'https://example.com/task/CH-1001-02-01', 2, 0,
 1  , 60, 2, N'{"type":"practice","rules":["identify_components"]}', 100.00, 60.00, NULL, NULL,  SYSUTCDATETIME(),
 N'seed', NULL, NULL);

-- 50202
INSERT INTO [dbo].[Contents]
(
    [Id],
    [ChapterId],
    [ContentType],
    [Title],
    [Description],
    [ContentData],
    [Attachment],
    [Video],
    [ResourceUrl],
    [SortOrder],
    [IsOptional],
    [IsActive],
    [EstimatedMinutes],
    [DifficultyLevel],
    [CompletionCriteria],
    [TotalScore],
    [PassScore],
    [ScorePoints],
    [ContentId],
    
    [CreatedTime],
    [CreatedBy],
    [ModifiedTime],
    [ModifiedBy]
)
VALUES
(60009, 50202, 2, N'2.2 指令与数据·文档', N'指令与数据表达', N'机器指令概念与数据编码……', NULL, NULL, NULL, 1, 0, 1, 35, 2, NULL, NULL, NULL,
 NULL, NULL, SYSUTCDATETIME(), N'seed', NULL, NULL);

INSERT INTO [dbo].[Contents]
(
    [Id],
    [ChapterId],
    [ContentType],
    [Title],
    [Description],
    [ContentData],
    [Attachment],
    [Video],
    [ResourceUrl],
    [SortOrder],
    [IsOptional],
    [IsActive],
    [EstimatedMinutes],
    [DifficultyLevel],
    [CompletionCriteria],
    [TotalScore],
    [PassScore],
    [ScorePoints],
    [ContentId],
    
    [CreatedTime],
    [CreatedBy],
    [ModifiedTime],
    [ModifiedBy]
)
VALUES
(60010, 50202, 11, N'2.2 指令与数据·实训任务', N'指令解码与数据转换', NULL, NULL, NULL, N'https://example.com/task/CH-1001-02-02', 2, 0,
 1  , 55, 2, N'{"type":"coding","rules":["convert_binary_hex"]}', 100.00, 60.00, NULL,  NULL, SYSUTCDATETIME(),
 N'seed', NULL, NULL);

-- 50203
INSERT INTO [dbo].[Contents]
(
    [Id],
    [ChapterId],
    [ContentType],
    [Title],
    [Description],
    [ContentData],
    [Attachment],
    [Video],
    [ResourceUrl],
    [SortOrder],
    [IsOptional],
    [IsActive],
    [EstimatedMinutes],
    [DifficultyLevel],
    [CompletionCriteria],
    [TotalScore],
    [PassScore],
    [ScorePoints],
    [ContentId],
    
    [CreatedTime],
    [CreatedBy],
    [ModifiedTime],
    [ModifiedBy]
)
VALUES
(60011, 50203, 2, N'2.3 存储层次·文档', N'缓存/主存/外存层次', N'多级存储体系与命中率……', NULL, NULL, NULL, 1, 0, 1, 30, 2, NULL, NULL, NULL,
 NULL, NULL, SYSUTCDATETIME(), N'seed', NULL, NULL);

INSERT INTO [dbo].[Contents]
(
    [Id],
    [ChapterId],
    [ContentType],
    [Title],
    [Description],
    [ContentData],
    [Attachment],
    [Video],
    [ResourceUrl],
    [SortOrder],
    [IsOptional],
    [IsActive],
    [EstimatedMinutes],
    [DifficultyLevel],
    [CompletionCriteria],
    [TotalScore],
    [PassScore],
    [ScorePoints],
    [ContentId],
    
    [CreatedTime],
    [CreatedBy],
    [ModifiedTime],
    [ModifiedBy]
)
VALUES
(60012, 50203, 11, N'2.3 存储层次·实训任务', N'缓存命中率实验', NULL, NULL, NULL, N'https://example.com/task/CH-1001-02-03', 2, 0, 1,
 50 , 2, N'{"type":"experiment","rules":["report_required"]}', 100.00, 60.00, NULL, NULL,  SYSUTCDATETIME(),
 N'seed', NULL, NULL);

-- 50301
INSERT INTO [dbo].[Contents]
(
    [Id],
    [ChapterId],
    [ContentType],
    [Title],
    [Description],
    [ContentData],
    [Attachment],
    [Video],
    [ResourceUrl],
    [SortOrder],
    [IsOptional],
    [IsActive],
    [EstimatedMinutes],
    [DifficultyLevel],
    [CompletionCriteria],
    [TotalScore],
    [PassScore],
    [ScorePoints],
    [ContentId],
    
    [CreatedTime],
    [CreatedBy],
    [ModifiedTime],
    [ModifiedBy]
)
VALUES
(60013, 50301, 2, N'3.1 进程线程·文档', N'并发基础', N'进程/线程/调度概念……', NULL, NULL, NULL, 1, 0, 1, 35, 2, NULL, NULL, NULL, NULL,
 NULL, SYSUTCDATETIME(), N'seed', NULL, NULL);

INSERT INTO [dbo].[Contents]
(
    [Id],
    [ChapterId],
    [ContentType],
    [Title],
    [Description],
    [ContentData],
    [Attachment],
    [Video],
    [ResourceUrl],
    [SortOrder],
    [IsOptional],
    [IsActive],
    [EstimatedMinutes],
    [DifficultyLevel],
    [CompletionCriteria],
    [TotalScore],
    [PassScore],
    [ScorePoints],
    [ContentId],
    
    [CreatedTime],
    [CreatedBy],
    [ModifiedTime],
    [ModifiedBy]
)
VALUES
(60014, 50301, 11, N'3.1 进程线程·实训任务', N'线程创建与同步演练', NULL, NULL, NULL, N'https://example.com/task/CH-1001-03-01', 2, 0,
 1  , 55, 2, N'{"type":"programming","rules":["no_deadlock"]}', 100.00, 60.00, NULL, NULL, SYSUTCDATETIME(),
 N'seed', NULL, NULL);

-- 50302
INSERT INTO [dbo].[Contents]
(
    [Id],
    [ChapterId],
    [ContentType],
    [Title],
    [Description],
    [ContentData],
    [Attachment],
    [Video],
    [ResourceUrl],
    [SortOrder],
    [IsOptional],
    [IsActive],
    [EstimatedMinutes],
    [DifficultyLevel],
    [CompletionCriteria],
    [TotalScore],
    [PassScore],
    [ScorePoints],
    [ContentId],
    
    [CreatedTime],
    [CreatedBy],
    [ModifiedTime],
    [ModifiedBy]
)
VALUES
(60015, 50302, 2, N'3.2 内存管理·文档', N'段/页/虚拟内存', N'内存管理策略与地址转换……', NULL, NULL, NULL, 1, 0, 1, 40, 2, NULL, NULL, NULL,
 NULL, NULL, SYSUTCDATETIME(), N'seed', NULL, NULL);

INSERT INTO [dbo].[Contents]
(
    [Id],
    [ChapterId],
    [ContentType],
    [Title],
    [Description],
    [ContentData],
    [Attachment],
    [Video],
    [ResourceUrl],
    [SortOrder],
    [IsOptional],
    [IsActive],
    [EstimatedMinutes],
    [DifficultyLevel],
    [CompletionCriteria],
    [TotalScore],
    [PassScore],
    [ScorePoints],
    [ContentId],
    
    [CreatedTime],
    [CreatedBy],
    [ModifiedTime],
    [ModifiedBy]
)
VALUES
(60016, 50302, 11, N'3.2 内存管理·实训任务', N'页表模拟与地址换算', NULL, NULL, NULL, N'https://example.com/task/CH-1001-03-02', 2, 0,
 1  , 60, 2, N'{"type":"simulation","rules":["page_table_ok"]}', 100.00, 60.00, NULL, NULL,  SYSUTCDATETIME(),
 N'seed', NULL, NULL);

-- 50303
INSERT INTO [dbo].[Contents]
(
    [Id],
    [ChapterId],
    [ContentType],
    [Title],
    [Description],
    [ContentData],
    [Attachment],
    [Video],
    [ResourceUrl],
    [SortOrder],
    [IsOptional],
    [IsActive],
    [EstimatedMinutes],
    [DifficultyLevel],
    [CompletionCriteria],
    [TotalScore],
    [PassScore],
    [ScorePoints],
    [ContentId],
    
    [CreatedTime],
    [CreatedBy],
    [ModifiedTime],
    [ModifiedBy]
)
VALUES
(60017, 50303, 2, N'3.3 文件与I/O·文档', N'文件系统基础', N'I/O 模型与文件组织……', NULL, NULL, NULL, 1, 0, 1, 30, 2, NULL, NULL, NULL,
 NULL, NULL, SYSUTCDATETIME(), N'seed', NULL, NULL);

INSERT INTO [dbo].[Contents]
(
    [Id],
    [ChapterId],
    [ContentType],
    [Title],
    [Description],
    [ContentData],
    [Attachment],
    [Video],
    [ResourceUrl],
    [SortOrder],
    [IsOptional],
    [IsActive],
    [EstimatedMinutes],
    [DifficultyLevel],
    [CompletionCriteria],
    [TotalScore],
    [PassScore],
    [ScorePoints],
    [ContentId],
    
    [CreatedTime],
    [CreatedBy],
    [ModifiedTime],
    [ModifiedBy]
)
VALUES
(60018, 50303, 11, N'3.3 文件与I/O·实训任务', N'文件操作与缓冲实验', NULL, NULL, NULL, N'https://example.com/task/CH-1001-03-03', 2, 0,
 1  , 50, 2, N'{"type":"lab","rules":["submit_code_and_report"]}', 100.00, 60.00, NULL, NULL,  SYSUTCDATETIME(),
 N'seed', NULL, NULL);

-- 50401
INSERT INTO [dbo].[Contents]
(
    [Id],
    [ChapterId],
    [ContentType],
    [Title],
    [Description],
    [ContentData],
    [Attachment],
    [Video],
    [ResourceUrl],
    [SortOrder],
    [IsOptional],
    [IsActive],
    [EstimatedMinutes],
    [DifficultyLevel],
    [CompletionCriteria],
    [TotalScore],
    [PassScore],
    [ScorePoints],
    [ContentId],
    
    [CreatedTime],
    [CreatedBy],
    [ModifiedTime],
    [ModifiedBy]
)
VALUES
(60019, 50401, 2, N'4.1 分层模型·文档', N'OSI 与 TCP/IP 模型', N'层次划分与职责……', NULL, NULL, NULL, 1, 0, 1, 35, 3, NULL, NULL, NULL,
 NULL, NULL, SYSUTCDATETIME(), N'seed', NULL, NULL);

INSERT INTO [dbo].[Contents]
(
    [Id],
    [ChapterId],
    [ContentType],
    [Title],
    [Description],
    [ContentData],
    [Attachment],
    [Video],
    [ResourceUrl],
    [SortOrder],
    [IsOptional],
    [IsActive],
    [EstimatedMinutes],
    [DifficultyLevel],
    [CompletionCriteria],
    [TotalScore],
    [PassScore],
    [ScorePoints],
    [ContentId],
    
    [CreatedTime],
    [CreatedBy],
    [ModifiedTime],
    [ModifiedBy]
)
VALUES
(60020, 50401, 11, N'4.1 分层模型·实训任务', N'抓包与协议识别', NULL, NULL, NULL, N'https://example.com/task/CH-1001-04-01', 2, 0, 1,
 55 , 3, N'{"type":"wireshark","rules":["identify_protocols"]}', 100.00, 60.00, NULL, NULL,  SYSUTCDATETIME(),
 N'seed', NULL, NULL);

-- 50402
INSERT INTO [dbo].[Contents]
(
    [Id],
    [ChapterId],
    [ContentType],
    [Title],
    [Description],
    [ContentData],
    [Attachment],
    [Video],
    [ResourceUrl],
    [SortOrder],
    [IsOptional],
    [IsActive],
    [EstimatedMinutes],
    [DifficultyLevel],
    [CompletionCriteria],
    [TotalScore],
    [PassScore],
    [ScorePoints],
    [ContentId],
    
    [CreatedTime],
    [CreatedBy],
    [ModifiedTime],
    [ModifiedBy]
)
VALUES
(60021, 50402, 2, N'4.2 网络协议·文档', N'IP/TCP/UDP/HTTP 概览', N'协议头与交互流程……', NULL, NULL, NULL, 1, 0, 1, 30, 3, NULL, NULL,
 NULL, NULL, NULL, SYSUTCDATETIME(), N'seed', NULL, NULL);

INSERT INTO [dbo].[Contents]
(
    [Id],
    [ChapterId],
    [ContentType],
    [Title],
    [Description],
    [ContentData],
    [Attachment],
    [Video],
    [ResourceUrl],
    [SortOrder],
    [IsOptional],
    [IsActive],
    [EstimatedMinutes],
    [DifficultyLevel],
    [CompletionCriteria],
    [TotalScore],
    [PassScore],
    [ScorePoints],
    [ContentId],
    
    [CreatedTime],
    [CreatedBy],
    [ModifiedTime],
    [ModifiedBy]
)
VALUES
(60022, 50402, 11, N'4.2 网络协议·实训任务', N'TCP 连接与HTTP 请求实验', NULL, NULL, NULL, N'https://example.com/task/CH-1001-04-02',
 2  , 0, 1, 50, 3, N'{"type":"network_lab","rules":["tcp_handshake","http_get"]}', 100.00, 60.00, NULL, NULL,
 SYSUTCDATETIME(), N'seed', NULL, NULL);

-- 50403
INSERT INTO [dbo].[Contents]
(
    [Id],
    [ChapterId],
    [ContentType],
    [Title],
    [Description],
    [ContentData],
    [Attachment],
    [Video],
    [ResourceUrl],
    [SortOrder],
    [IsOptional],
    [IsActive],
    [EstimatedMinutes],
    [DifficultyLevel],
    [CompletionCriteria],
    [TotalScore],
    [PassScore],
    [ScorePoints],
    [ContentId],
    
    [CreatedTime],
    [CreatedBy],
    [ModifiedTime],
    [ModifiedBy]
)
VALUES
(60023, 50403, 2, N'4.3 局域网互联网·文档', N'交换/路由/组网', N'LAN/WAN 与基础组网……', NULL, NULL, NULL, 1, 0, 1, 30, 3, NULL, NULL,
 NULL, NULL, NULL, SYSUTCDATETIME(), N'seed', NULL, NULL);

INSERT INTO [dbo].[Contents]
(
    [Id],
    [ChapterId],
    [ContentType],
    [Title],
    [Description],
    [ContentData],
    [Attachment],
    [Video],
    [ResourceUrl],
    [SortOrder],
    [IsOptional],
    [IsActive],
    [EstimatedMinutes],
    [DifficultyLevel],
    [CompletionCriteria],
    [TotalScore],
    [PassScore],
    [ScorePoints],
    [ContentId],
    
    [CreatedTime],
    [CreatedBy],
    [ModifiedTime],
    [ModifiedBy]
)
VALUES
(60024, 50403, 11, N'4.3 局域网互联网·实训任务', N'子网划分与路由配置', NULL, NULL, NULL, N'https://example.com/task/CH-1001-04-03', 2, 0,
 1  , 55, 3, N'{"type":"config","rules":["subnetting_ok","route_ok"]}', 100.00, 60.00, NULL, NULL, 
 SYSUTCDATETIME(), N'seed', NULL, NULL);

-- 50501
INSERT INTO [dbo].[Contents]
(
    [Id],
    [ChapterId],
    [ContentType],
    [Title],
    [Description],
    [ContentData],
    [Attachment],
    [Video],
    [ResourceUrl],
    [SortOrder],
    [IsOptional],
    [IsActive],
    [EstimatedMinutes],
    [DifficultyLevel],
    [CompletionCriteria],
    [TotalScore],
    [PassScore],
    [ScorePoints],
    [ContentId],
    
    [CreatedTime],
    [CreatedBy],
    [ModifiedTime],
    [ModifiedBy]
)
VALUES
(60025, 50501, 2, N'5.1 文档编辑·文档', N'文档排版技巧', N'段落样式、页眉页脚、目录……', NULL, NULL, NULL, 1, 0, 1, 25, 1, NULL, NULL, NULL,
 NULL, NULL, SYSUTCDATETIME(), N'seed', NULL, NULL);

INSERT INTO [dbo].[Contents]
(
    [Id],
    [ChapterId],
    [ContentType],
    [Title],
    [Description],
    [ContentData],
    [Attachment],
    [Video],
    [ResourceUrl],
    [SortOrder],
    [IsOptional],
    [IsActive],
    [EstimatedMinutes],
    [DifficultyLevel],
    [CompletionCriteria],
    [TotalScore],
    [PassScore],
    [ScorePoints],
    [ContentId],
    
    [CreatedTime],
    [CreatedBy],
    [ModifiedTime],
    [ModifiedBy]
)
VALUES
(60026, 50501, 11, N'5.1 文档编辑·实训任务', N'撰写规范技术文档', NULL, NULL, NULL, N'https://example.com/task/CH-1001-05-01', 2, 0, 1,
 45 , 1, N'{"type":"assignment","rules":["template_required"]}', 100.00, 60.00, NULL, NULL,  SYSUTCDATETIME(),
 N'seed', NULL, NULL);

-- 50502
INSERT INTO [dbo].[Contents]
(
    [Id],
    [ChapterId],
    [ContentType],
    [Title],
    [Description],
    [ContentData],
    [Attachment],
    [Video],
    [ResourceUrl],
    [SortOrder],
    [IsOptional],
    [IsActive],
    [EstimatedMinutes],
    [DifficultyLevel],
    [CompletionCriteria],
    [TotalScore],
    [PassScore],
    [ScorePoints],
    [ContentId],
    
    [CreatedTime],
    [CreatedBy],
    [ModifiedTime],
    [ModifiedBy]
)
VALUES
(60027, 50502, 2, N'5.2 表格与数据·文档', N'数据录入与图表', N'公式、透视表与可视化……', NULL, NULL, NULL, 1, 0, 1, 30, 1, NULL, NULL, NULL,
 NULL, NULL, SYSUTCDATETIME(), N'seed', NULL, NULL);

INSERT INTO [dbo].[Contents]
(
    [Id],
    [ChapterId],
    [ContentType],
    [Title],
    [Description],
    [ContentData],
    [Attachment],
    [Video],
    [ResourceUrl],
    [SortOrder],
    [IsOptional],
    [IsActive],
    [EstimatedMinutes],
    [DifficultyLevel],
    [CompletionCriteria],
    [TotalScore],
    [PassScore],
    [ScorePoints],
    [ContentId],
    
    [CreatedTime],
    [CreatedBy],
    [ModifiedTime],
    [ModifiedBy]
)
VALUES
(60028, 50502, 11, N'5.2 表格与数据·实训任务', N'制作销售统计报表', NULL, NULL, NULL, N'https://example.com/task/CH-1001-05-02', 2, 0,
 1  , 50, 1, N'{"type":"practice","rules":["xlsx_submit"]}', 100.00, 60.00, NULL, NULL,  SYSUTCDATETIME(),
 N'seed', NULL, NULL);

-- 50503
INSERT INTO [dbo].[Contents]
(
    [Id],
    [ChapterId],
    [ContentType],
    [Title],
    [Description],
    [ContentData],
    [Attachment],
    [Video],
    [ResourceUrl],
    [SortOrder],
    [IsOptional],
    [IsActive],
    [EstimatedMinutes],
    [DifficultyLevel],
    [CompletionCriteria],
    [TotalScore],
    [PassScore],
    [ScorePoints],
    [ContentId],
    
    [CreatedTime],
    [CreatedBy],
    [ModifiedTime],
    [ModifiedBy]
)
VALUES
(60029, 50503, 2, N'5.3 演示与协作·文档', N'演示设计与协作', N'主题/母版/动画与协作……', NULL, NULL, NULL, 1, 0, 1, 25, 1, NULL, NULL, NULL,
 NULL, NULL, SYSUTCDATETIME(), N'seed', NULL, NULL);

INSERT INTO [dbo].[Contents]
(
    [Id],
    [ChapterId],
    [ContentType],
    [Title],
    [Description],
    [ContentData],
    [Attachment],
    [Video],
    [ResourceUrl],
    [SortOrder],
    [IsOptional],
    [IsActive],
    [EstimatedMinutes],
    [DifficultyLevel],
    [CompletionCriteria],
    [TotalScore],
    [PassScore],
    [ScorePoints],
    [ContentId],
    
    [CreatedTime],
    [CreatedBy],
    [ModifiedTime],
    [ModifiedBy]
)
VALUES
(60030, 50503, 11, N'5.3 演示与协作·实训任务', N'制作并讲解演示文稿', NULL, NULL, NULL, N'https://example.com/task/CH-1001-05-03', 2, 0,
 1  , 45, 1, N'{"type":"presentation","rules":["deliver_talk"]}', 100.00, 60.00, NULL, NULL,  SYSUTCDATETIME(),
 N'seed', NULL, NULL);

SET IDENTITY_INSERT [dbo].[Contents] OFF;

/****** 
 * Resources 表测试数据 - 15条课程资源
 * 
 * 说明：
 * - ResourceType: 1=文档 2=视频 3=图片 4=音频 5=压缩包 6=代码 7=其他
 * - FileSize: 字节数（示例值）
 * - PageView: 浏览次数（初始值为0）
 * - SortOrder: 排序权重
 * - IsDeleted: 0=未删除 1=已删除
 * - CreatedTime: 使用 SYSUTCDATETIME() 或具体时间
 * - 所有字段值都符合表结构定义的类型与长度限制
 ******/

SET IDENTITY_INSERT [dbo].[Resources] ON;

INSERT INTO [dbo].[Resources]
(
    [Id],
    [Name],
    [Content],
    [ResourceType],
    [Url],
    [FilePath],
    [FileSize],
    [PageView],
    [SortOrder],
    [CreatedTime],
    [CreatedBy],
    [ModifiedTime],
    [ModifiedBy],
    [IsDeleted],
    [DeletedTime]
)
VALUES
-- 1. 计算机基础课程资源
(1001, N'计算机基础-第1章 绪论讲义', N'计算机基础课程第1章讲义，包含课程简介、学习目标与基本概念', 1, 
 N'/resources/cs-basic/ch01-intro.pdf', N'D:\Resources\cs-basic\ch01-intro.pdf', 2048576, 0, 100, 
 SYSUTCDATETIME(), N'seed', NULL, NULL, 0, NULL),

(1002, N'计算机基础-硬件组成演示视频', N'计算机硬件组成部分的详细演示视频，包括CPU、内存、存储等部件的识别与功能说明', 2,
 N'https://cdn.example.com/videos/cs-basic-hardware.mp4', N'D:\Resources\cs-basic\hardware-demo.mp4', 524288000, 0, 110,
 SYSUTCDATETIME(), N'seed', NULL, NULL, 0, NULL),

(1003, N'计算机基础-操作系统概念图解', N'操作系统基本概念的可视化图解资源，包含进程、线程、内存管理等核心概念的图表', 3,
 N'/resources/cs-basic/os-concepts.png', N'D:\Resources\cs-basic\os-concepts.png', 3145728, 0, 120,
 SYSUTCDATETIME(), N'seed', NULL, NULL, 0, NULL),

(1004, N'计算机基础-网络协议讲座音频', N'网络协议基础讲座的音频录制，详细讲解TCP/IP模型与常见协议', 4,
 N'https://cdn.example.com/audio/network-protocols.mp3', N'D:\Resources\cs-basic\network-audio.mp3', 52428800, 0, 130,
 SYSUTCDATETIME(), N'seed', NULL, NULL, 0, NULL),

(1005, N'计算机基础-实验工具包', N'包含网络抓包工具、虚拟机镜像等实验所需工具的压缩包', 5,
 N'/resources/cs-basic/lab-tools.zip', N'D:\Resources\cs-basic\lab-tools.zip', 1073741824, 0, 140,
 SYSUTCDATETIME(), N'seed', NULL, NULL, 0, NULL),

-- 2. 数据结构与算法课程资源
(1006, N'数据结构-排序算法代码示例', N'包含冒泡排序、快速排序、归并排序等多种排序算法的完整C++实现代码', 6,
 N'/resources/dsa/sorting-algorithms.cpp', N'D:\Resources\dsa\sorting-algorithms.cpp', 65536, 0, 150,
 SYSUTCDATETIME(), N'seed', NULL, NULL, 0, NULL),

(1007, N'数据结构-二叉树遍历讲义', N'二叉树的前序、中序、后序遍历以及层序遍历的详细讲义与示例', 1,
 N'/resources/dsa/binary-tree-traversal.pdf', N'D:\Resources\dsa\binary-tree-traversal.pdf', 1572864, 0, 160,
 SYSUTCDATETIME(), N'seed', NULL, NULL, 0, NULL),

(1008, N'数据结构-图论算法演示视频', N'Dijkstra最短路径、BFS、DFS等图论算法的动画演示视频', 2,
 N'https://cdn.example.com/videos/graph-algorithms.mp4', N'D:\Resources\dsa\graph-demo.mp4', 786432000, 0, 170,
 SYSUTCDATETIME(), N'seed', NULL, NULL, 0, NULL),

(1009, N'数据结构-复杂度分析参考表', N'常见数据结构与算法的时间复杂度、空间复杂度对比表格', 3,
 N'/resources/dsa/complexity-chart.png', N'D:\Resources\dsa\complexity-chart.png', 2097152, 0, 180,
 SYSUTCDATETIME(), N'seed', NULL, NULL, 0, NULL),

-- 3. 高等数学课程资源
(1010, N'高等数学-微积分基础讲座', N'微积分基础概念讲座音频，包含极限、导数、积分的直观理解', 4,
 N'https://cdn.example.com/audio/calculus-basics.mp3', N'D:\Resources\calculus\basics-audio.mp3', 104857600, 0, 190,
 SYSUTCDATETIME(), N'seed', NULL, NULL, 0, NULL),

(1011, N'高等数学-泰勒级数展开表', N'常见函数的泰勒级数展开式与收敛域参考表', 3,
 N'/resources/calculus/taylor-series.png', N'D:\Resources\calculus\taylor-series.png', 1048576, 0, 200,
 SYSUTCDATETIME(), N'seed', NULL, NULL, 0, NULL),

(1012, N'高等数学-积分计算工具包', N'包含数值积分、符号积分等计算工具与示例代码的压缩包', 5,
 N'/resources/calculus/integration-tools.zip', N'D:\Resources\calculus\integration-tools.zip', 536870912, 0, 210,
 SYSUTCDATETIME(), N'seed', NULL, NULL, 0, NULL),

-- 4. 大学物理课程资源
(1013, N'大学物理-力学实验视频', N'经典力学实验演示视频，包含自由落体、斜面运动等经典实验', 2,
 N'https://cdn.example.com/videos/physics-mechanics.mp4', N'D:\Resources\physics\mechanics-exp.mp4', 629145600, 0, 220,
 SYSUTCDATETIME(), N'seed', NULL, NULL, 0, NULL),

(1014, N'大学物理-电磁学公式手册', N'电磁学常用公式、定律与推导过程的详细手册', 1,
 N'/resources/physics/em-formulas.pdf', N'D:\Resources\physics\em-formulas.pdf', 3145728, 0, 230,
 SYSUTCDATETIME(), N'seed', NULL, NULL, 0, NULL),

(1015, N'大学物理-光学现象图集', N'光学现象的高质量图片集合，包含干涉、衍射、偏振等现象的实拍与示意图', 3,
 N'/resources/physics/optics-images.zip', N'D:\Resources\physics\optics-images.zip', 314572800, 0, 240,
 SYSUTCDATETIME(), N'seed', NULL, NULL, 0, NULL);

SET IDENTITY_INSERT [dbo].[Resources] OFF;

-- 插入测评表测试数据
USE [EDUA];
GO
SET NOCOUNT ON;


DECLARE @NowUtc          datetime2(7) = SYSUTCDATETIME();
DECLARE @BaseStart       datetime2(7) = DATEADD(DAY, 1, @NowUtc);
DECLARE @TestPaperId     bigint       = 1;   -- 预设的试卷Id（请根据实际数据调整）
DECLARE @CreatedBy       nvarchar(100) = N'seed';

INSERT INTO [dbo].[Quizzes] (
    [Name],[Code],[Description],[Type],[PracticeType],[ContentType],[Status],[CoverUrl],
    [EnableAutoOperationScore],[IsActive],[SortOrder],[StartTime],[EndTime],[Duration],
    [IsFlexibleTime],[OnlyVisibleOnExamDay],[PassScore],[ShowScoreAfterSubmit],[AllowViewWrongAnswers],
    [MaxAttempts],[IsDifferentForEach],[ShuffleQuestions],[ShuffleOptions],[MonitorWindowBlur],
    [ShowHelp],[AllowViewAnswer],[AllowViewExplanation],[Instructions],[HasHalftime],
    [HalftimeStartTime],[HalftimeEndTime],[IsJudgeTimeRestricted],[JudgeStartTime],[JudgeEndTime],
    [IncludeAllTeachers],[CourseId],[TestPaperId],[TestPaperId1],[TestPaperId2],
    [CreatedTime],[CreatedBy],[ModifiedTime],[ModifiedBy]
)
VALUES
-- 课程 1001（计算机基础）x3
(N'计算机基础期末测验A', N'QZ-20251215-001', N'计算机基础课程期末测验（A卷），覆盖计算机组成、操作系统与网络基础。', 1, NULL, 1, 2, N'/upload/quizzes/quiz001.jpg',
 0, 1, 100, DATEADD(DAY, 1, @BaseStart), DATEADD(MINUTE, 90, DATEADD(DAY, 1, @BaseStart)), 90,
 0, 0, 60.00, 1, 0,
 1, 0, 0, 0, 1,
 0, 0, 0, N'请按考场纪律答题，禁止切屏。', 0,
 NULL, NULL, 0, NULL, NULL,
 0, 1001, @TestPaperId, @TestPaperId, @TestPaperId,
 @NowUtc, @CreatedBy, NULL, NULL),

(N'计算机基础阶段测验B', N'QZ-20251215-002', N'计算机基础阶段性测验（B卷），偏向操作系统与办公软件。', 2, 3, 1, 2, N'/upload/quizzes/quiz002.jpg',
 0, 1, 120, DATEADD(DAY, 2, @BaseStart), DATEADD(MINUTE, 60, DATEADD(DAY, 2, @BaseStart)), 60,
 1, 0, 60.00, 1, 1,
 2, 0, 1, 1, 1,
 0, 0, 0, N'可多次尝试取最高分。', 0,
 NULL, NULL, 0, NULL, NULL,
 0, 1001, @TestPaperId, @TestPaperId, @TestPaperId,
 @NowUtc, @CreatedBy, NULL, NULL),

(N'计算机网络专项练习C', N'QZ-20251215-003', N'网络基础专项练习，包含常见网络模型、协议与排错场景。', 2, 1, 1, 2, N'/upload/quizzes/quiz003.jpg',
 0, 1, 130, DATEADD(DAY, 3, @BaseStart), DATEADD(MINUTE, 45, DATEADD(DAY, 3, @BaseStart)), 45,
 1, 0, 60.00, 1, 1,
 3, 0, 1, 1, 1,
 0, 0, 0, N'练习模式：交卷后可查看错题与解析。', 0,
 NULL, NULL, 0, NULL, NULL,
 0, 1001, @TestPaperId, @TestPaperId, @TestPaperId,
 @NowUtc, @CreatedBy, NULL, NULL),

-- 课程 1002（数据结构与算法）x3
(N'数据结构阶段测验I', N'QZ-20251215-004', N'线性表、栈与队列、树基础内容检测。', 1, NULL, 1, 2, N'/upload/quizzes/quiz004.jpg',
 0, 1, 110, DATEADD(DAY, 1, @BaseStart), DATEADD(MINUTE, 60, DATEADD(DAY, 1, @BaseStart)), 60,
 0, 0, 60.00, 1, 0,
 1, 0, 1, 1, 1,
 0, 0, 0, N'答题前请先阅读注意事项。', 0,
 NULL, NULL, 0, NULL, NULL,
 0, 1002, @TestPaperId, @TestPaperId, @TestPaperId,
 @NowUtc, @CreatedBy, NULL, NULL),

(N'算法设计强化训练II', N'QZ-20251215-005', N'排序、查找、递归与动态规划训练，含多样化题型。', 2, 3, 1, 2, N'/upload/quizzes/quiz005.jpg',
 0, 1, 115, DATEADD(DAY, 2, @BaseStart), DATEADD(MINUTE, 75, DATEADD(DAY, 2, @BaseStart)), 75,
 1, 0, 70.00, 1, 1,
 3, 0, 1, 1, 1,
 0, 0, 0, N'强化训练可重复作答，鼓励多练。', 0,
 NULL, NULL, 0, NULL, NULL,
 0, 1002, @TestPaperId, @TestPaperId, @TestPaperId,
 @NowUtc, @CreatedBy, NULL, NULL),

(N'树与图综合测验III', N'QZ-20251215-006', N'树与图相关综合考察，覆盖遍历与最短路径基础。', 1, NULL, 1, 2, N'/upload/quizzes/quiz006.jpg',
 0, 1, 125, DATEADD(DAY, 3, @BaseStart), DATEADD(MINUTE, 90, DATEADD(DAY, 3, @BaseStart)), 90,
 0, 0, 60.00, 1, 0,
 1, 0, 1, 1, 1,
 0, 0, 0, N'闭卷测验，严禁作弊。', 0,
 NULL, NULL, 0, NULL, NULL,
 0, 1002, @TestPaperId, @TestPaperId, @TestPaperId,
 @NowUtc, @CreatedBy, NULL, NULL),

-- 课程 1003（高等数学）x3
(N'高等数学阶段测验I', N'QZ-20251215-007', N'极限与导数、微分基础检测。', 1, NULL, 1, 2, N'/upload/quizzes/quiz007.jpg',
 0, 1, 100, DATEADD(DAY, 1, @BaseStart), DATEADD(MINUTE, 60, DATEADD(DAY, 1, @BaseStart)), 60,
 0, 0, 60.00, 1, 0,
 1, 0, 1, 1, 1,
 0, 0, 0, N'请自备草稿纸，注意演算步骤。', 0,
 NULL, NULL, 0, NULL, NULL,
 0, 1003, @TestPaperId, @TestPaperId, @TestPaperId,
 @NowUtc, @CreatedBy, NULL, NULL),

(N'积分与多元函数测验II', N'QZ-20251215-008', N'定积分、不定积分与多元函数偏导。', 1, NULL, 1, 2, N'/upload/quizzes/quiz008.jpg',
 0, 1, 105, DATEADD(DAY, 2, @BaseStart), DATEADD(MINUTE, 90, DATEADD(DAY, 2, @BaseStart)), 90,
 0, 0, 60.00, 1, 0,
 1, 0, 1, 1, 1,
 0, 0, 0, N'注意作答规范，书写整洁。', 0,
 NULL, NULL, 0, NULL, NULL,
 0, 1003, @TestPaperId, @TestPaperId, @TestPaperId,
 @NowUtc, @CreatedBy, NULL, NULL),

(N'微分方程模拟考试III', N'QZ-20251215-009', N'常微分方程基础综合模拟，含典型解法。', 2, 4, 1, 2, N'/upload/quizzes/quiz009.jpg',
 0, 1, 110, DATEADD(DAY, 3, @BaseStart), DATEADD(MINUTE, 120, DATEADD(DAY, 3, @BaseStart)), 120,
 0, 0, 60.00, 1, 1,
 2, 0, 1, 1, 1,
 0, 0, 0, N'模拟考试，交卷后可回看错题与解析。', 1,
 DATEADD(MINUTE, 60, DATEADD(DAY, 3, @BaseStart)), DATEADD(MINUTE, 75, DATEADD(DAY, 3, @BaseStart)), 0, NULL, NULL,
 0, 1003, @TestPaperId, @TestPaperId, @TestPaperId,
 @NowUtc, @CreatedBy, NULL, NULL),

-- 课程 1004（大学物理）x3
(N'大学物理阶段测验I', N'QZ-20251215-010', N'力学与热学基础测验。', 1, NULL, 1, 2, N'/upload/quizzes/quiz010.jpg',
 0, 1, 100, DATEADD(DAY, 1, @BaseStart), DATEADD(MINUTE, 60, DATEADD(DAY, 1, @BaseStart)), 60,
 0, 0, 60.00, 1, 0,
 1, 0, 1, 1, 1,
 0, 0, 0, N'实验相关题仅考查原理理解。', 0,
 NULL, NULL, 0, NULL, NULL,
 0, 1004, @TestPaperId, @TestPaperId, @TestPaperId,
 @NowUtc, @CreatedBy, NULL, NULL),

(N'电磁学与光学测验II', N'QZ-20251215-011', N'电磁学基础与几何光学、波动光学。', 1, NULL, 1, 2, N'/upload/quizzes/quiz011.jpg',
 0, 1, 110, DATEADD(DAY, 2, @BaseStart), DATEADD(MINUTE, 75, DATEADD(DAY, 2, @BaseStart)), 75,
 0, 0, 60.00, 1, 0,
 1, 0, 1, 1, 1,
 0, 0, 0, N'注意单位换算与有效数字。', 0,
 NULL, NULL, 0, NULL, NULL,
 0, 1004, @TestPaperId, @TestPaperId, @TestPaperId,
 @NowUtc, @CreatedBy, NULL, NULL),

(N'近代物理综合测验III', N'QZ-20251215-012', N'近代物理入门综合考察。', 1, NULL, 1, 2, N'/upload/quizzes/quiz012.jpg',
 0, 1, 120, DATEADD(DAY, 3, @BaseStart), DATEADD(MINUTE, 90, DATEADD(DAY, 3, @BaseStart)), 90,
 0, 0, 60.00, 1, 0,
 1, 0, 1, 1, 1,
 0, 0, 0, N'请独立完成作答，严禁互相讨论。', 0,
 NULL, NULL, 0, NULL, NULL,
 0, 1004, @TestPaperId, @TestPaperId, @TestPaperId,
 @NowUtc, @CreatedBy, NULL, NULL),

-- 课程 1005（大学英语四/六级）x3
(N'大学英语四级模拟A', N'QZ-20251215-013', N'四级模拟（A卷），含听力（不计）、阅读、翻译与写作。', 2, 4, 1, 2, N'/upload/quizzes/quiz013.jpg',
 0, 1, 100, DATEADD(DAY, 1, @BaseStart), DATEADD(MINUTE, 130, DATEADD(DAY, 1, @BaseStart)), 130,
 0, 0, 60.00, 1, 1,
 2, 0, 1, 1, 1,
 0, 0, 0, N'模拟试卷，交卷后可查看错题。', 0,
 NULL, NULL, 0, NULL, NULL,
 0, 1005, @TestPaperId, @TestPaperId, @TestPaperId,
 @NowUtc, @CreatedBy, NULL, NULL),

(N'大学英语六级模拟B', N'QZ-20251215-014', N'六级模拟（B卷），提高阅读与写作能力。', 2, 4, 1, 2, N'/upload/quizzes/quiz014.jpg',
 0, 1, 110, DATEADD(DAY, 2, @BaseStart), DATEADD(MINUTE, 140, DATEADD(DAY, 2, @BaseStart)), 140,
 0, 0, 60.00, 1, 1,
 2, 0, 1, 1, 1,
 0, 0, 0, N'模拟试卷，建议在安静环境完成。', 0,
 NULL, NULL, 0, NULL, NULL,
 0, 1005, @TestPaperId, @TestPaperId, @TestPaperId,
 @NowUtc, @CreatedBy, NULL, NULL),

(N'大学英语综合训练C', N'QZ-20251215-015', N'词汇与语法强化训练，适配四/六级共同要求。', 2, 3, 1, 2, N'/upload/quizzes/quiz015.jpg',
 0, 1, 120, DATEADD(DAY, 3, @BaseStart), DATEADD(MINUTE, 60, DATEADD(DAY, 3, @BaseStart)), 60,
 1, 0, 60.00, 1, 1,
 3, 0, 1, 1, 1,
 0, 0, 0, N'强化训练可多次作答，建议间隔复习。', 0,
 NULL, NULL, 0, NULL, NULL,
 0, 1005, @TestPaperId, @TestPaperId, @TestPaperId,
 @NowUtc, @CreatedBy, NULL, NULL);
GO

-- 小贴士：
-- 1) 若 TestPapers 表中不存在 Id=@TestPaperId 的记录，请先插入对应试卷或调整 @TestPaperId。
-- 2) 如需将起止时间改为本地时区，可用 SYSDATETIME()/GETDATE() 替换 SYSUTCDATETIME()。

-- 测试试卷数据
USE [EDUA];
GO
SET NOCOUNT ON;

-- 为确保与已插入的 Quizzes(TestPaperId=1) 外键关联成功，这里显式插入 Id=1..15
SET IDENTITY_INSERT [dbo].[TestPapers] ON;

INSERT INTO [dbo].[TestPapers] (
    [Id],[Name],[Code],[Description],[Type],[Status],[Difficulty],[Scope],
    [IsActive],[IsComposed],[SortOrder],[TotalScore],[PassScore],[QuestionCount],
    [Tags],[QuestionBankId],[CreatedTime],[CreatedBy],[ModifiedTime],[ModifiedBy]
) VALUES
(1 ,N'计算机基础试卷A', N'TP-20251215-001', N'覆盖计算机组成、操作系统、网络等核心知识点（A卷）。',
 1,2,2,1, 1,1,100, 100.00,60.00,50, N'计算机基础,操作系统,网络', NULL, SYSUTCDATETIME(), N'seed', NULL, NULL),

(2 ,N'计算机基础试卷B', N'TP-20251215-002', N'计算机基础阶段性测评（B卷），偏向操作系统与办公应用。',
 1,2,2,1, 1,1,110, 100.00,60.00,45, N'计算机基础,办公软件', NULL, SYSUTCDATETIME(), N'seed', NULL, NULL),

(3 ,N'计算机网络专项试卷C', N'TP-20251215-003', N'网络分层模型、协议与排错场景专项练习（C卷）。',
 2,2,2,1, 1,0,120, 100.00,60.00,40, N'网络,协议,模型', NULL, SYSUTCDATETIME(), N'seed', NULL, NULL),

(4 ,N'数据结构阶段试卷I', N'TP-20251215-004', N'线性表、栈队列、树与图基础内容检测（I卷）。',
 1,2,2,1, 1,1,100, 100.00,60.00,60, N'数据结构,树,图', NULL, SYSUTCDATETIME(), N'seed', NULL, NULL),

(5 ,N'算法设计强化试卷II', N'TP-20251215-005', N'排序、查找、递归与动态规划综合强化（II卷）。',
 2,2,2,1, 1,0,110, 100.00,70.00,55, N'算法,排序,查找,递归,DP', NULL, SYSUTCDATETIME(), N'seed', NULL, NULL),

(6 ,N'树与图综合试卷III', N'TP-20251215-006', N'树与图遍历、最短路径、连通性综合考察（III卷）。',
 1,2,3,1, 1,1,120, 100.00,60.00,50, N'树,图,遍历,最短路径', NULL, SYSUTCDATETIME(), N'seed', NULL, NULL),

(7 ,N'高等数学阶段试卷I', N'TP-20251215-007', N'极限、导数与微分基础检测（I卷）。',
 1,2,2,1, 1,1,100, 100.00,60.00,50, N'高数,极限,导数,微分', NULL, SYSUTCDATETIME(), N'seed', NULL, NULL),

(8 ,N'积分与多元函数试卷II', N'TP-20251215-008', N'定积分/不定积分与多元函数偏导（II卷）。',
 1,2,2,1, 1,1,105, 100.00,60.00,60, N'积分,多元函数,偏导', NULL, SYSUTCDATETIME(), N'seed', NULL, NULL),

(9 ,N'微分方程模拟试卷III', N'TP-20251215-009', N'常微分方程基础综合模拟，含典型解法（III卷）。',
 2,2,3,1, 1,0,110, 100.00,60.00,65, N'微分方程,解法,模拟', NULL, SYSUTCDATETIME(), N'seed', NULL, NULL),

(10,N'大学物理阶段试卷I', N'TP-20251215-010', N'力学与热学基础测验（I卷）。',
 1,2,2,1, 1,1,100, 100.00,60.00,45, N'力学,热学,基础', NULL, SYSUTCDATETIME(), N'seed', NULL, NULL),

(11,N'电磁学与光学试卷II', N'TP-20251215-011', N'电磁学基础与几何/波动光学综合考察（II卷）。',
 1,2,2,1, 1,1,110, 100.00,60.00,55, N'电磁学,光学,综合', NULL, SYSUTCDATETIME(), N'seed', NULL, NULL),

(12,N'近代物理综合试卷III', N'TP-20251215-012', N'近代物理入门综合考察（III卷）。',
 1,2,2,1, 1,1,120, 100.00,60.00,50, N'近代物理,综合', NULL, SYSUTCDATETIME(), N'seed', NULL, NULL),

(13,N'大学英语四级模拟A卷', N'TP-20251215-013', N'四级模拟（A卷）：阅读、翻译与写作为主。',
 2,2,2,1, 1,0,100, 100.00,60.00,60, N'CET4,阅读,翻译,写作', NULL, SYSUTCDATETIME(), N'seed', NULL, NULL),

(14,N'大学英语六级模拟B卷', N'TP-20251215-014', N'六级模拟（B卷）：词汇与阅读提升。',
 2,2,3,1, 1,0,110, 100.00,60.00,65, N'CET6,词汇,阅读', NULL, SYSUTCDATETIME(), N'seed', NULL, NULL),

(15,N'大学英语综合训练C卷', N'TP-20251215-015', N'词汇与语法强化训练，兼顾四/六级要求（C卷）。',
 2,2,2,1, 1,0,120, 100.00,60.00,40, N'英语,词汇,语法,强化', NULL, SYSUTCDATETIME(), N'seed', NULL, NULL);

SET IDENTITY_INSERT [dbo].[TestPapers] OFF;
GO


SET NOCOUNT ON;

-- ========================================
-- 插入 Jobs 表测试数据（5条）
-- ========================================
SET IDENTITY_INSERT [dbo].[Jobs] ON;

INSERT INTO [dbo].[Jobs] (
    [Id],[JobCategory],[Status],[Total],[Succeeded],[Failed],[Progress],
    [StartedAt],[FinishedAt],[MetaJson],
    [CreatedTime],[CreatedBy],[CreateId],[ModifiedTime],[ModifiedBy],
    [OrgId],[IsDeleted],[DeletedTime]
) VALUES
(1, N'QO', 2, 10, 10, 0, 100, 
 DATEADD(HOUR, -2, SYSUTCDATETIME()), DATEADD(HOUR, -1, SYSUTCDATETIME()), 
 N'{"source":"batch_import","batchNo":"B20251218001","priority":"high"}',
 SYSUTCDATETIME(), N'admin', 1001, NULL, NULL, 1, 0, NULL),

(2, N'QO', 1, 20, 8, 2, 50, 
 DATEADD(MINUTE, -30, SYSUTCDATETIME()), NULL, 
 N'{"source":"manual_create","category":"question_ocr","fileType":"pdf"}',
 SYSUTCDATETIME(), N'teacher_zhang', 1002, NULL, NULL, 1, 0, NULL),

(3, N'DataSync', 4, 50, 45, 5, 100, 
 DATEADD(HOUR, -5, SYSUTCDATETIME()), DATEADD(HOUR, -4, SYSUTCDATETIME()), 
 N'{"source":"scheduled_task","syncType":"incremental","targetSystem":"backup"}',
 SYSUTCDATETIME(), N'system', 1000, SYSUTCDATETIME(), N'system', 1, 0, NULL),

(4, N'Export', 0, 100, 0, 0, 0, 
 NULL, NULL, 
 N'{"source":"user_request","exportFormat":"excel","includeImages":true}',
 SYSUTCDATETIME(), N'teacher_li', 1003, NULL, NULL, 2, 0, NULL),

(5, N'QO', 3, 15, 0, 15, 100, 
 DATEADD(HOUR, -3, SYSUTCDATETIME()), DATEADD(HOUR, -2, SYSUTCDATETIME()), 
 N'{"source":"api_call","errorCode":"TIMEOUT","retryCount":3}',
 SYSUTCDATETIME(), N'api_user', 1004, SYSUTCDATETIME(), N'admin', 1, 0, NULL);

SET IDENTITY_INSERT [dbo].[Jobs] OFF;
GO

-- ========================================
-- 插入 JobItems 表测试数据（10条，全部关联到 JobId=1）
-- ========================================
SET IDENTITY_INSERT [dbo].[JobItems] ON;

INSERT INTO [dbo].[JobItems] (
    [Id],[JobId],[Status],[PayloadJson],[ResultJson],[IssuesJson],
    [FinishedTime],[CreatedTime],[CreatedBy],[CreateId],
    [ModifiedTime],[ModifiedBy],[OrgId],[IsDeleted],[DeletedTime]
) VALUES
(1, 1, 2, 
 N'{"fileName":"math_chapter1.pdf","pageNo":1,"segmentId":"seg_001"}',
 N'{"questionId":10001,"questionType":"SingleChoice","extractedText":"1+1=?"}',
 NULL,
 DATEADD(MINUTE, -90, SYSUTCDATETIME()), SYSUTCDATETIME(), N'admin', 1001, NULL, NULL, 1, 0, NULL),

(2, 1, 2, 
 N'{"fileName":"math_chapter1.pdf","pageNo":1,"segmentId":"seg_002"}',
 N'{"questionId":10002,"questionType":"MultipleChoice","extractedText":"选择所有质数"}',
 NULL,
 DATEADD(MINUTE, -88, SYSUTCDATETIME()), SYSUTCDATETIME(), N'admin', 1001, NULL, NULL, 1, 0, NULL),

(3, 1, 2, 
 N'{"fileName":"math_chapter1.pdf","pageNo":2,"segmentId":"seg_003"}',
 N'{"questionId":10003,"questionType":"TrueFalse","extractedText":"圆周率是无理数"}',
 NULL,
 DATEADD(MINUTE, -85, SYSUTCDATETIME()), SYSUTCDATETIME(), N'admin', 1001, NULL, NULL, 1, 0, NULL),

(4, 1, 2, 
 N'{"fileName":"math_chapter1.pdf","pageNo":2,"segmentId":"seg_004"}',
 N'{"questionId":10004,"questionType":"FillBlank","extractedText":"勾股定理公式为___"}',
 NULL,
 DATEADD(MINUTE, -82, SYSUTCDATETIME()), SYSUTCDATETIME(), N'admin', 1001, NULL, NULL, 1, 0, NULL),

(5, 1, 2, 
 N'{"fileName":"math_chapter1.pdf","pageNo":3,"segmentId":"seg_005"}',
 N'{"questionId":10005,"questionType":"ShortAnswer","extractedText":"解释微积分基本定理"}',
 NULL,
 DATEADD(MINUTE, -78, SYSUTCDATETIME()), SYSUTCDATETIME(), N'admin', 1001, NULL, NULL, 1, 0, NULL),

(6, 1, 2, 
 N'{"fileName":"math_chapter1.pdf","pageNo":3,"segmentId":"seg_006"}',
 N'{"questionId":10006,"questionType":"SingleChoice","extractedText":"函数的导数表示什么"}',
 NULL,
 DATEADD(MINUTE, -75, SYSUTCDATETIME()), SYSUTCDATETIME(), N'admin', 1001, NULL, NULL, 1, 0, NULL),

(7, 1, 2, 
 N'{"fileName":"math_chapter1.pdf","pageNo":4,"segmentId":"seg_007"}',
 N'{"questionId":10007,"questionType":"Calculation","extractedText":"计算定积分∫(0,1)x²dx"}',
 NULL,
 DATEADD(MINUTE, -72, SYSUTCDATETIME()), SYSUTCDATETIME(), N'admin', 1001, NULL, NULL, 1, 0, NULL),

(8, 1, 2, 
 N'{"fileName":"math_chapter1.pdf","pageNo":4,"segmentId":"seg_008"}',
 N'{"questionId":10008,"questionType":"Proof","extractedText":"证明根号2是无理数"}',
 NULL,
 DATEADD(MINUTE, -68, SYSUTCDATETIME()), SYSUTCDATETIME(), N'admin', 1001, NULL, NULL, 1, 0, NULL),

(9, 1, 2, 
 N'{"fileName":"math_chapter1.pdf","pageNo":5,"segmentId":"seg_009"}',
 N'{"questionId":10009,"questionType":"Application","extractedText":"应用题：火车速度问题"}',
 NULL,
 DATEADD(MINUTE, -65, SYSUTCDATETIME()), SYSUTCDATETIME(), N'admin', 1001, NULL, NULL, 1, 0, NULL),

(10, 1, 2, 
 N'{"fileName":"math_chapter1.pdf","pageNo":5,"segmentId":"seg_010"}',
 N'{"questionId":10010,"questionType":"Comprehensive","extractedText":"综合题：函数与几何结合"}',
 NULL,
 DATEADD(MINUTE, -62, SYSUTCDATETIME()), SYSUTCDATETIME(), N'admin', 1001, NULL, NULL, 1, 0, NULL);

SET IDENTITY_INSERT [dbo].[JobItems] OFF;
GO
SET NOCOUNT ON;

-- ==========================================
-- JSET NOCOUNT ON;

-- ==========================================
-- Jobs 表测试数据 (5条)
-- ==========================================
SET IDENTITY_INSERT [dbo].[Jobs] ON;

INSERT INTO [dbo].[Jobs] (
    [Id],[JobCategory],[Status],[Total],[Succeeded],[Failed],[Progress],
    [StartedAt],[FinishedAt],[MetaJson],
    [CreatedTime],[CreatedBy],[CreateId],[ModifiedTime],[ModifiedBy],
    [OrgId],[IsDeleted],[DeletedTime]
) VALUES
(1, N'QO', 2, 10, 10, 0, 100,
 DATEADD(HOUR, -2, SYSUTCDATETIME()), DATEADD(HOUR, -1, SYSUTCDATETIME()),
 N'{"source":"batch_import","fileId":1001,"fileName":"questions_batch_001.xlsx","totalRows":10}',
 SYSUTCDATETIME(), N'admin', 1, NULL, NULL, NULL, 0, NULL),

(2, N'QO', 1, 20, 15, 2, 85,
 DATEADD(MINUTE, -30, SYSUTCDATETIME()), NULL,
 N'{"source":"ai_generation","model":"gpt-4","subject":"数据结构","difficulty":"medium"}',
 SYSUTCDATETIME(), N'admin', 1, NULL, NULL, NULL, 0, NULL),

(3, N'QO', 4, 15, 12, 3, 100,
 DATEADD(HOUR, -5, SYSUTCDATETIME()), DATEADD(HOUR, -4, SYSUTCDATETIME()),
 N'{"source":"manual_input","category":"算法题","tags":["排序","查找"]}',
 SYSUTCDATETIME(), N'teacher01', 2, NULL, NULL, NULL, 0, NULL),

(4, N'QO', 0, 50, 0, 0, 0,
 NULL, NULL,
 N'{"source":"scheduled_task","scheduledTime":"2025-12-19T00:00:00Z","priority":"low"}',
 SYSUTCDATETIME(), N'system', 1, NULL, NULL, NULL, 0, NULL),

(5, N'QO', 3, 8, 0, 8, 100,
 DATEADD(HOUR, -3, SYSUTCDATETIME()), DATEADD(HOUR, -2, SYSUTCDATETIME()),
 N'{"source":"api_import","apiEndpoint":"https://api.example.com/questions","errorCode":"TIMEOUT"}',
 SYSUTCDATETIME(), N'admin', 1, NULL, NULL, NULL, 0, NULL);

SET IDENTITY_INSERT [dbo].[Jobs] OFF;
GO

-- ==========================================
-- JobItems 表测试数据 (10条, 全部关联到JobId=1)
-- ==========================================
SET IDENTITY_INSERT [dbo].[JobItems] ON;

INSERT INTO [dbo].[JobItems] (
    [Id],[JobId],[Status],[PayloadJson],[ResultJson],[IssuesJson],[FinishedTime],
    [CreatedTime],[CreatedBy],[CreateId],[ModifiedTime],[ModifiedBy],
    [OrgId],[IsDeleted],[DeletedTime]
) VALUES
(1, 1, 2, 
 N'{"rowIndex":1,"questionText":"什么是数据结构?","type":"SingleChoice","difficulty":1}',
 N'{"questionId":5001,"createdAt":"2025-12-18T13:30:00Z","validationPassed":true}',
 NULL,
 DATEADD(MINUTE, -90, SYSUTCDATETIME()),
 DATEADD(MINUTE, -120, SYSUTCDATETIME()), N'admin', 1, NULL, NULL, NULL, 0, NULL),

(2, 1, 2,
 N'{"rowIndex":2,"questionText":"栈的特点是什么?","type":"MultipleChoice","difficulty":2}',
 N'{"questionId":5002,"createdAt":"2025-12-18T13:32:00Z","validationPassed":true}',
 NULL,
 DATEADD(MINUTE, -88, SYSUTCDATETIME()),
 DATEADD(MINUTE, -120, SYSUTCDATETIME()), N'admin', 1, NULL, NULL, NULL, 0, NULL),

(3, 1, 2,
 N'{"rowIndex":3,"questionText":"请描述快速排序算法","type":"Essay","difficulty":3}',
 N'{"questionId":5003,"createdAt":"2025-12-18T13:35:00Z","validationPassed":true}',
 NULL,
 DATEADD(MINUTE, -85, SYSUTCDATETIME()),
 DATEADD(MINUTE, -120, SYSUTCDATETIME()), N'admin', 1, NULL, NULL, NULL, 0, NULL),

(4, 1, 2,
 N'{"rowIndex":4,"questionText":"二叉树的遍历方式有哪些?","type":"SingleChoice","difficulty":2}',
 N'{"questionId":5004,"createdAt":"2025-12-18T13:38:00Z","validationPassed":true}',
 NULL,
 DATEADD(MINUTE, -82, SYSUTCDATETIME()),
 DATEADD(MINUTE, -120, SYSUTCDATETIME()), N'admin', 1, NULL, NULL, NULL, 0, NULL),

(5, 1, 2,
 N'{"rowIndex":5,"questionText":"哈希表的冲突解决方法","type":"MultipleChoice","difficulty":2}',
 N'{"questionId":5005,"createdAt":"2025-12-18T13:40:00Z","validationPassed":true}',
 NULL,
 DATEADD(MINUTE, -80, SYSUTCDATETIME()),
 DATEADD(MINUTE, -120, SYSUTCDATETIME()), N'admin', 1, NULL, NULL, NULL, 0, NULL),

(6, 1, 2,
 N'{"rowIndex":6,"questionText":"链表和数组的区别","type":"Essay","difficulty":2}',
 N'{"questionId":5006,"createdAt":"2025-12-18T13:43:00Z","validationPassed":true}',
 NULL,
 DATEADD(MINUTE, -77, SYSUTCDATETIME()),
 DATEADD(MINUTE, -120, SYSUTCDATETIME()), N'admin', 1, NULL, NULL, NULL, 0, NULL),

(7, 1, 2,
 N'{"rowIndex":7,"questionText":"图的深度优先遍历","type":"SingleChoice","difficulty":3}',
 N'{"questionId":5007,"createdAt":"2025-12-18T13:45:00Z","validationPassed":true}',
 NULL,
 DATEADD(MINUTE, -75, SYSUTCDATETIME()),
 DATEADD(MINUTE, -120, SYSUTCDATETIME()), N'admin', 1, NULL, NULL, NULL, 0, NULL),

(8, 1, 2,
 N'{"rowIndex":8,"questionText":"堆排序的时间复杂度","type":"SingleChoice","difficulty":2}',
 N'{"questionId":5008,"createdAt":"2025-12-18T13:48:00Z","validationPassed":true}',
 NULL,
 DATEADD(MINUTE, -72, SYSUTCDATETIME()),
 DATEADD(MINUTE, -120, SYSUTCDATETIME()), N'admin', 1, NULL, NULL, NULL, 0, NULL),

(9, 1, 2,
 N'{"rowIndex":9,"questionText":"动态规划的基本思想","type":"Essay","difficulty":3}',
 N'{"questionId":5009,"createdAt":"2025-12-18T13:50:00Z","validationPassed":true}',
 NULL,
 DATEADD(MINUTE, -70, SYSUTCDATETIME()),
 DATEADD(MINUTE, -120, SYSUTCDATETIME()), N'admin', 1, NULL, NULL, NULL, 0, NULL),

(10, 1, 2,
 N'{"rowIndex":10,"questionText":"红黑树的特性","type":"MultipleChoice","difficulty":3}',
 N'{"questionId":5010,"createdAt":"2025-12-18T13:52:00Z","validationPassed":true}',
 NULL,
 DATEADD(MINUTE, -68, SYSUTCDATETIME()),
 DATEADD(MINUTE, -120, SYSUTCDATETIME()), N'admin', 1, NULL, NULL, NULL, 0, NULL);

SET IDENTITY_INSERT [dbo].[JobItems] OFF;
GO