using Domain.Entities.Learning;
using Domain.Entities.Testing;
using Domain.Enums.Testing;
using Domain.Enums.Learning;

namespace DataAccess.Seeders.Demo
{
    public partial class DemoDataSeeder
    {
        // 课程数据 (15条)
        private static readonly List<Course> Courses = new()
        {
            new() { Id = 1001, Name = "计算机基础", Code = "C1001", Description = "计算机组成、操作系统、网络与办公应用基础", Summary = "计算机通识基础", Cover = "/upload/courses/cs-basic.jpg", Tags = "计算机基础,入门", Level = CourseLevel.Beginner, Status = CourseStatus.Published, IsActive = true, SortOrder = 100, Price = 0, EstimatedHours = 32, CreatedBy = "seed", CreatedTime = DateTime.Now },
            new() { Id = 1002, Name = "数据结构与算法", Code = "C1002", Description = "线性表、树、图、排序与查找等", Summary = "DSA基础", Cover = "/upload/courses/dsa.jpg", Tags = "数据结构,算法", Level = CourseLevel.Intermediate, Status = CourseStatus.Published, IsActive = true, SortOrder = 110, Price = 0, EstimatedHours = 48, CreatedBy = "seed", CreatedTime = DateTime.Now },
            new() { Id = 1003, Name = "高等数学", Code = "C1003", Description = "极限、导数、积分、多元微积分", Summary = "工科高数", Cover = "/upload/courses/calculus.jpg", Tags = "高等数学,微积分", Level = CourseLevel.Intermediate, Status = CourseStatus.Published, IsActive = true, SortOrder = 120, Price = 0, EstimatedHours = 64, CreatedBy = "seed", CreatedTime = DateTime.Now },
            new() { Id = 1004, Name = "大学物理", Code = "C1004", Description = "力学、热学、电磁学、光学", Summary = "理工基础物理", Cover = "/upload/courses/college-physics.jpg", Tags = "物理,电磁,力学", Level = CourseLevel.Intermediate, Status = CourseStatus.Published, IsActive = true, SortOrder = 130, Price = 0, EstimatedHours = 48, CreatedBy = "seed", CreatedTime = DateTime.Now },
            new() { Id = 1005, Name = "大学英语（四/六级）", Code = "C1005", Description = "四/六级应试与能力提升", Summary = "英语能力", Cover = "/upload/courses/cet.jpg", Tags = "英语,CET4,CET6", Level = CourseLevel.Beginner, Status = CourseStatus.Published, IsActive = true, SortOrder = 140, Price = 0, EstimatedHours = 32, CreatedBy = "seed", CreatedTime = DateTime.Now },
            // ... 其他课程按需添加，这里先添加关键的几个用于关联
            new() { Id = 1006, Name = "线性代数", Code = "C1006", Description = "矩阵、行列式、特征值与向量", Summary = "线代基础", Cover = "/upload/courses/linear-algebra.jpg", Tags = "线性代数,矩阵", Level = CourseLevel.Intermediate, Status = CourseStatus.Published, IsActive = true, SortOrder = 150, Price = 0, EstimatedHours = 32, CreatedBy = "seed", CreatedTime = DateTime.Now },
            new() { Id = 1007, Name = "概率论与数理统计", Code = "C1007", Description = "随机变量、分布及统计推断", Summary = "概率统计", Cover = "/upload/courses/prob-stats.jpg", Tags = "概率,统计", Level = CourseLevel.Intermediate, Status = CourseStatus.Published, IsActive = true, SortOrder = 160, Price = 0, EstimatedHours = 32, CreatedBy = "seed", CreatedTime = DateTime.Now },
            new() { Id = 1010, Name = "经济学与管理学基础", Code = "C1010", Description = "微观/宏观与管理学原理", Summary = "经管入门", Cover = "/upload/courses/econ-mgmt.jpg", Tags = "经济,管理", Level = CourseLevel.Beginner, Status = CourseStatus.Published, IsActive = true, SortOrder = 190, Price = 0, EstimatedHours = 32, CreatedBy = "seed", CreatedTime = DateTime.Now },
            new() { Id = 1011, Name = "心理学导论", Code = "C1011", Description = "知觉、记忆、学习与社会心理", Summary = "心理学通识", Cover = "/upload/courses/psychology.jpg", Tags = "心理学,记忆", Level = CourseLevel.Beginner, Status = CourseStatus.Published, IsActive = true, SortOrder = 200, Price = 0, EstimatedHours = 32, CreatedBy = "seed", CreatedTime = DateTime.Now },
            new() { Id = 1012, Name = "法学基础", Code = "C1012", Description = "法理、宪法与民法通则", Summary = "法律基础", Cover = "/upload/courses/law.jpg", Tags = "法学,宪法", Level = CourseLevel.Beginner, Status = CourseStatus.Published, IsActive = false, SortOrder = 210, Price = 0, EstimatedHours = 32, CreatedBy = "seed", CreatedTime = DateTime.Now },
        };

        // 题库数据 (15条) - 显式指定Id与CourseId对应
        private static readonly List<QuestionBank> QuestionBanks = new()
        {
            new() { Id = 1001, Name = "计算机基础题库（大专/本科）", Description = "面向大专及本科阶段的计算机基础核心知识题库", CourseId = 1001, IsActive = true, SortOrder = 100, Cover = "/upload/questionbanks/cs-basic.jpg", Tags = "计算机基础,操作系统,网络,办公软件", QuestionCount = 120, CreatedBy = "seed", CreatedTime = DateTime.Now },
            new() { Id = 1002, Name = "数据结构与算法题库", Description = "针对大专/本科阶段常见的数据结构与算法设计", CourseId = 1002, IsActive = true, SortOrder = 110, Cover = "/upload/questionbanks/dsa.jpg", Tags = "数据结构,算法,排序,查找,递归", QuestionCount = 180, CreatedBy = "seed", CreatedTime = DateTime.Now },
            new() { Id = 1003, Name = "高等数学题库", Description = "覆盖极限、导数与微分、积分等核心模块", CourseId = 1003, IsActive = true, SortOrder = 120, Cover = "/upload/questionbanks/calculus.jpg", Tags = "高等数学,微积分,导数,积分", QuestionCount = 200, CreatedBy = "seed", CreatedTime = DateTime.Now },
            new() { Id = 1004, Name = "大学物理题库", Description = "涵盖力学、热学、电磁学、光学与近代物理", CourseId = 1004, IsActive = true, SortOrder = 130, Cover = "/upload/questionbanks/college-physics.jpg", Tags = "力学,电磁学,光学,热学", QuestionCount = 160, CreatedBy = "seed", CreatedTime = DateTime.Now },
            new() { Id = 1005, Name = "大学英语四/六级备考题库", Description = "围绕CET-4/6考试需求", CourseId = 1005, IsActive = true, SortOrder = 140, Cover = "/upload/questionbanks/cet.jpg", Tags = "英语,CET4,CET6,阅读,写作", QuestionCount = 300, CreatedBy = "seed", CreatedTime = DateTime.Now },
            new() { Id = 1006, Name = "线性代数题库", Description = "覆盖矩阵运算、行列式、线性方程组", CourseId = 1006, IsActive = true, SortOrder = 150, Cover = "/upload/questionbanks/linear-algebra.jpg", Tags = "线性代数,矩阵,特征值", QuestionCount = 150, CreatedBy = "seed", CreatedTime = DateTime.Now },
            new() { Id = 1007, Name = "概率论与数理统计题库", Description = "从随机事件与概率到数理统计", CourseId = 1007, IsActive = true, SortOrder = 160, Cover = "/upload/questionbanks/prob-stats.jpg", Tags = "概率论,统计,分布,假设检验", QuestionCount = 170, CreatedBy = "seed", CreatedTime = DateTime.Now },
            new() { Id = 1008, Name = "电子电路基础题库", Description = "涵盖电路基本定律、暂态分析等", CourseId = 1008, IsActive = true, SortOrder = 170, Cover = "/upload/questionbanks/circuit.jpg", Tags = "电路,基尔霍夫,正弦稳态", QuestionCount = 140, CreatedBy = "seed", CreatedTime = DateTime.Now },
            new() { Id = 1010, Name = "经济学与管理学基础题库", Description = "覆盖微观/宏观经济学要点、管理学基本原理", CourseId = 1010, IsActive = true, SortOrder = 190, Cover = "/upload/questionbanks/econ-mgmt.jpg", Tags = "经济学,管理学,微观,宏观", QuestionCount = 125, CreatedBy = "seed", CreatedTime = DateTime.Now },
            new() { Id = 1011, Name = "心理学导论题库", Description = "介绍心理学基础概念、知觉与注意", CourseId = 1011, IsActive = true, SortOrder = 200, Cover = "/upload/questionbanks/psychology.jpg", Tags = "心理学,记忆,社会心理", QuestionCount = 90, CreatedBy = "seed", CreatedTime = DateTime.Now },
            new() { Id = 1012, Name = "法学基础题库", Description = "涵盖法理学、宪法学与民法通则", CourseId = 1012, IsActive = false, SortOrder = 210, Cover = "/upload/questionbanks/law.jpg", Tags = "法理学,宪法,民法", QuestionCount = 80, CreatedBy = "seed", CreatedTime = DateTime.Now },
        };

        // 题目分类数据
        // 注意：Id 我们手动指定以建立层级关系
        private static readonly List<QuestionCategory> QuestionCategories = new()
        {
            // 计算机基础题库 (BankId=1001, CourseId=1001)
            new() { Id = 2001, Name = "操作系统", Description = "进程、内存、文件等核心模块", QuestionBankId = 1001, CourseId = 1001, Level = 1, Path = "/2001/", SortOrder = 100, Icon = "cpu", CreatedBy = "seed", CreatedTime = DateTime.Now },
            new() { Id = 2002, Name = "进程与线程", Description = "进程状态、调度、线程模型等", QuestionBankId = 1001, CourseId = 1001, ParentId = 2001, Level = 2, Path = "/2001/2002/", SortOrder = 110, Icon = "timer", CreatedBy = "seed", CreatedTime = DateTime.Now },
            new() { Id = 2003, Name = "内存管理", Description = "分页、分段、虚拟内存等", QuestionBankId = 1001, CourseId = 1001, ParentId = 2001, Level = 2, Path = "/2001/2003/", SortOrder = 120, Icon = "memory", CreatedBy = "seed", CreatedTime = DateTime.Now },
            new() { Id = 2004, Name = "分页与分段", Description = "分页/分段内存管理对比与转换", QuestionBankId = 1001, CourseId = 1001, ParentId = 2003, Level = 3, Path = "/2001/2003/2004/", SortOrder = 130, Icon = "grid", CreatedBy = "seed", CreatedTime = DateTime.Now },

            new() { Id = 2010, Name = "计算机网络", Description = "网络模型、协议与传输控制", QuestionBankId = 1001, CourseId = 1001, Level = 1, Path = "/2010/", SortOrder = 200, Icon = "network", CreatedBy = "seed", CreatedTime = DateTime.Now },
            new() { Id = 2011, Name = "网络模型", Description = "OSI 与 TCP/IP 分层模型", QuestionBankId = 1001, CourseId = 1001, ParentId = 2010, Level = 2, Path = "/2010/2011/", SortOrder = 210, Icon = "layer", CreatedBy = "seed", CreatedTime = DateTime.Now },
            new() { Id = 2012, Name = "传输控制", Description = "TCP/UDP、拥塞控制等", QuestionBankId = 1001, CourseId = 1001, ParentId = 2010, Level = 2, Path = "/2010/2012/", SortOrder = 220, Icon = "tcp", CreatedBy = "seed", CreatedTime = DateTime.Now },
            new() { Id = 2013, Name = "TCP/IP分层", Description = "链路、网络、传输、应用分层细节", QuestionBankId = 1001, CourseId = 1001, ParentId = 2011, Level = 3, Path = "/2010/2011/2013/", SortOrder = 230, Icon = "tcpip", CreatedBy = "seed", CreatedTime = DateTime.Now },

            new() { Id = 2020, Name = "办公软件", Description = "常用办公应用与技巧", QuestionBankId = 1001, CourseId = 1001, Level = 1, Path = "/2020/", SortOrder = 300, Icon = "office", CreatedBy = "seed", CreatedTime = DateTime.Now },
            new() { Id = 2021, Name = "Excel", Description = "数据处理、函数与图表", QuestionBankId = 1001, CourseId = 1001, ParentId = 2020, Level = 2, Path = "/2020/2021/", SortOrder = 310, Icon = "excel", CreatedBy = "seed", CreatedTime = DateTime.Now },

            // 数据结构与算法题库 (BankId=1002, CourseId=1002)
            new() { Id = 2100, Name = "线性表", Description = "顺序表与链表基础", QuestionBankId = 1002, CourseId = 1002, Level = 1, Path = "/2100/", SortOrder = 400, Icon = "list", CreatedBy = "seed", CreatedTime = DateTime.Now },
            new() { Id = 2101, Name = "顺序表", Description = "数组实现与复杂度分析", QuestionBankId = 1002, CourseId = 1002, ParentId = 2100, Level = 2, Path = "/2100/2101/", SortOrder = 410, Icon = "array", CreatedBy = "seed", CreatedTime = DateTime.Now },
            new() { Id = 2102, Name = "链表", Description = "单链表、双向链表与操作", QuestionBankId = 1002, CourseId = 1002, ParentId = 2100, Level = 2, Path = "/2100/2102/", SortOrder = 420, Icon = "link", CreatedBy = "seed", CreatedTime = DateTime.Now },
            new() { Id = 2103, Name = "双向链表", Description = "前驱/后继与插入删除实现", QuestionBankId = 1002, CourseId = 1002, ParentId = 2102, Level = 3, Path = "/2100/2102/2103/", SortOrder = 430, Icon = "double", CreatedBy = "seed", CreatedTime = DateTime.Now },

            new() { Id = 2110, Name = "树结构", Description = "遍历、二叉树与平衡树", QuestionBankId = 1002, CourseId = 1002, Level = 1, Path = "/2110/", SortOrder = 500, Icon = "tree", CreatedBy = "seed", CreatedTime = DateTime.Now },
            new() { Id = 2111, Name = "二叉树", Description = "遍历/递归与非递归实现", QuestionBankId = 1002, CourseId = 1002, ParentId = 2110, Level = 2, Path = "/2110/2111/", SortOrder = 510, Icon = "btree", CreatedBy = "seed", CreatedTime = DateTime.Now },
            new() { Id = 2112, Name = "平衡树", Description = "AVL/红黑树等平衡机制", QuestionBankId = 1002, CourseId = 1002, ParentId = 2110, Level = 2, Path = "/2110/2112/", SortOrder = 520, Icon = "avl", CreatedBy = "seed", CreatedTime = DateTime.Now },
            new() { Id = 2113, Name = "AVL旋转", Description = "LL/LR/RR/RL 旋转实现", QuestionBankId = 1002, CourseId = 1002, ParentId = 2112, Level = 3, Path = "/2110/2112/2113/", SortOrder = 530, Icon = "rotate", CreatedBy = "seed", CreatedTime = DateTime.Now },

            new() { Id = 2120, Name = "图论", Description = "图的表示、遍历与最短路径", QuestionBankId = 1002, CourseId = 1002, Level = 1, Path = "/2120/", SortOrder = 600, Icon = "graph", CreatedBy = "seed", CreatedTime = DateTime.Now },
            new() { Id = 2121, Name = "最短路径", Description = "Dijkstra/Bellman-Ford 等", QuestionBankId = 1002, CourseId = 1002, ParentId = 2120, Level = 2, Path = "/2120/2121/", SortOrder = 610, Icon = "shortest", CreatedBy = "seed", CreatedTime = DateTime.Now },

            // 补充的显式分类 (用于关联题目) - 映射到上面的逻辑，或者新增
            // SQL中用了 3001~3006
            new() { Id = 3001, Name = "操作系统基础", Description = "进程/线程/内存/文件/设备等基础概念", QuestionBankId = 1001, CourseId = 1001, Level = 1, Path = "/3001/", SortOrder = 100, Icon = "icon-os", CreatedBy = "seed", CreatedTime = DateTime.Now },
            new() { Id = 3002, Name = "计算机网络基础", Description = "OSI/TCP-IP分层、IP、路由、HTTP/TLS等", QuestionBankId = 1001, CourseId = 1001, Level = 1, Path = "/3002/", SortOrder = 110, Icon = "icon-network", CreatedBy = "seed", CreatedTime = DateTime.Now },
            new() { Id = 3003, Name = "数据结构", Description = "线性表、栈队列、树、图、哈希等", QuestionBankId = 1002, CourseId = 1002, Level = 1, Path = "/3003/", SortOrder = 120, Icon = "icon-ds", CreatedBy = "seed", CreatedTime = DateTime.Now },
            new() { Id = 3004, Name = "算法", Description = "排序、查找、递归、动态规划、贪心等", QuestionBankId = 1002, CourseId = 1002, Level = 1, Path = "/3004/", SortOrder = 130, Icon = "icon-alg", CreatedBy = "seed", CreatedTime = DateTime.Now },
            new() { Id = 3005, Name = "微积分基础", Description = "极限、导数与微分、积分、级数与应用", QuestionBankId = 1003, CourseId = 1003, Level = 1, Path = "/3005/", SortOrder = 140, Icon = "icon-calculus", CreatedBy = "seed", CreatedTime = DateTime.Now },
            new() { Id = 3006, Name = "线性代数基础", Description = "向量、矩阵、行列式、特征值/向量、相似对角化等", QuestionBankId = 1003, CourseId = 1003, Level = 1, Path = "/3006/", SortOrder = 150, Icon = "icon-linear", CreatedBy = "seed", CreatedTime = DateTime.Now },
        };

        // 题目数据 (30条)
        private static readonly List<Question> Questions = new()
        {
            // 操作系统基础 (3001)
            new() { Id = 4001, Type = QuestionType.SingleChoice, Title = "进程与线程的主要区别是？", Content = "关于进程与线程，下列说法正确的是：", Options = "{\"A\":\"进程是资源分配单位\",\"B\":\"线程是CPU调度单位\",\"C\":\"进程间地址空间隔离\",\"D\":\"线程共享进程资源\"}", Answer = "A,B,C,D", Difficulty = QuestionDifficulty.Easy, Score = 2.00m, CategoryId = 3001, IsVisible = true, IsActive = true, SortOrder = 100, Tags = "操作系统,进程,线程", CreatedBy = "seed", CreatedTime = DateTime.Now },
            new() { Id = 4002, Type = QuestionType.TrueFalse, Title = "用户态与内核态", Content = "操作系统将 CPU 特权级分为用户态与内核态。对或错？", Answer = "对", Difficulty = QuestionDifficulty.Easy, Score = 1.00m, CategoryId = 3001, IsVisible = true, IsActive = true, SortOrder = 110, Tags = "内核态,用户态", CreatedBy = "seed", CreatedTime = DateTime.Now },
            new() { Id = 4003, Type = QuestionType.SingleChoice, Title = "内存管理-分页", Content = "分页存储管理中，地址转换依赖于：", Options = "{\"A\":\"页表\",\"B\":\"段表\",\"C\":\"快表(TLB)\",\"D\":\"重定位寄存器\"}", Answer = "A,C", Difficulty = QuestionDifficulty.Easy, Score = 2.00m, CategoryId = 3001, IsVisible = true, IsActive = true, SortOrder = 120, Tags = "内存,分页,TLB", CreatedBy = "seed", CreatedTime = DateTime.Now },
            new() { Id = 4004, Type = QuestionType.FillInBlank, Title = "文件系统基本单位", Content = "Unix 类系统中文件的最小逻辑存储单位是（填写术语）", Answer = "块", Difficulty = QuestionDifficulty.Easy, Score = 2.00m, CategoryId = 3001, IsVisible = true, IsActive = true, SortOrder = 130, Tags = "文件系统,块", CreatedBy = "seed", CreatedTime = DateTime.Now },
            new() { Id = 4005, Type = QuestionType.Essay, Title = "死锁产生条件简述", Content = "请简述死锁产生的必要条件。", Answer = "互斥、占有且等待、不可抢占、循环等待", Difficulty = QuestionDifficulty.Medium, Score = 3.00m, CategoryId = 3001, IsVisible = true, IsActive = true, SortOrder = 140, Tags = "死锁,银行家算法", CreatedBy = "seed", CreatedTime = DateTime.Now },

            // 计算机网络基础 (3002)
            new() { Id = 4006, Type = QuestionType.SingleChoice, Title = "OSI 七层模型", Content = "OSI 七层模型自下而上依次为：", Options = "{\"A\":\"物数网传会表应\",\"B\":\"物数网传会表应(正确)\",\"C\":\"物理-数据链路-网络-传输-会话-表示-应用\",\"D\":\"以上说法都不对\"}", Answer = "C", Difficulty = QuestionDifficulty.Easy, Score = 1.00m, CategoryId = 3002, IsVisible = true, IsActive = true, SortOrder = 150, Tags = "OSI,模型", CreatedBy = "seed", CreatedTime = DateTime.Now },
            new() { Id = 4007, Type = QuestionType.TrueFalse, Title = "TCP 与 UDP", Content = "TCP 为面向连接，UDP 为无连接。", Answer = "对", Difficulty = QuestionDifficulty.Easy, Score = 1.00m, CategoryId = 3002, IsVisible = true, IsActive = true, SortOrder = 160, Tags = "TCP,UDP", CreatedBy = "seed", CreatedTime = DateTime.Now },
            new() { Id = 4008, Type = QuestionType.MultipleChoice, Title = "HTTP 状态码", Content = "以下哪些属于 4xx 客户端错误？", Options = "{\"A\":\"200\",\"B\":\"301\",\"C\":\"404\",\"D\":\"403\"}", Answer = "C,D", Difficulty = QuestionDifficulty.Easy, Score = 2.00m, CategoryId = 3002, IsVisible = true, IsActive = true, SortOrder = 170, Tags = "HTTP,状态码", CreatedBy = "seed", CreatedTime = DateTime.Now },
            new() { Id = 4009, Type = QuestionType.SingleChoice, Title = "IP 地址分类", Content = "以下属于私有地址的是：", Options = "{\"A\":\"10.0.0.0/8\",\"B\":\"172.16.0.0/12\",\"C\":\"192.168.0.0/16\",\"D\":\"8.8.8.0/24\"}", Answer = "A,B,C", Difficulty = QuestionDifficulty.Easy, Score = 2.00m, CategoryId = 3002, IsVisible = true, IsActive = true, SortOrder = 180, Tags = "IP,私有地址", CreatedBy = "seed", CreatedTime = DateTime.Now },

            // 数据结构 (3003)
            new() { Id = 4010, Type = QuestionType.SingleChoice, Title = "栈与队列", Content = "下列关于栈与队列描述正确的是：", Options = "{\"A\":\"栈先入后出\",\"B\":\"队列先入先出\",\"C\":\"队列只能从队尾出\",\"D\":\"栈只能从栈底入\"}", Answer = "A,B", Difficulty = QuestionDifficulty.Easy, Score = 1.00m, CategoryId = 3003, IsVisible = true, IsActive = true, SortOrder = 100, Tags = "栈,队列", CreatedBy = "seed", CreatedTime = DateTime.Now },
            new() { Id = 4011, Type = QuestionType.TrueFalse, Title = "哈希冲突", Content = "常见的哈希冲突解决策略包括开放定址与链地址。", Answer = "对", Difficulty = QuestionDifficulty.Easy, Score = 2.00m, CategoryId = 3003, IsVisible = true, IsActive = true, SortOrder = 110, Tags = "哈希,冲突", CreatedBy = "seed", CreatedTime = DateTime.Now },
            new() { Id = 4012, Type = QuestionType.FillInBlank, Title = "二叉树遍历", Content = "给定一棵二叉树，若已知中序与先序序列，则可唯一确定二叉树结构（填“对/错”）", Answer = "对", Difficulty = QuestionDifficulty.Medium, Score = 3.00m, CategoryId = 3003, IsVisible = true, IsActive = true, SortOrder = 120, Tags = "二叉树,遍历", CreatedBy = "seed", CreatedTime = DateTime.Now },
            new() { Id = 4013, Type = QuestionType.Essay, Title = "图的最短路", Content = "请简述 Dijkstra 与 Bellman-Ford 的主要差异与适用场景。", Answer = "单源最短路；前者边权非负，后者允许负权且可检出负环", Difficulty = QuestionDifficulty.Hard, Score = 4.00m, CategoryId = 3003, IsVisible = true, IsActive = true, SortOrder = 130, Tags = "最短路,图", CreatedBy = "seed", CreatedTime = DateTime.Now },

            // 算法 (3004)
            new() { Id = 4014, Type = QuestionType.MultipleChoice, Title = "排序算法稳定性", Content = "以下稳定的排序算法是：", Options = "{\"A\":\"冒泡排序\",\"B\":\"选择排序\",\"C\":\"插入排序\",\"D\":\"归并排序\"}", Answer = "A,C,D", Difficulty = QuestionDifficulty.Easy, Score = 2.00m, CategoryId = 3004, IsVisible = true, IsActive = true, SortOrder = 140, Tags = "排序,稳定性", CreatedBy = "seed", CreatedTime = DateTime.Now },
            new() { Id = 4015, Type = QuestionType.SingleChoice, Title = "时间复杂度", Content = "二分查找的时间复杂度为：", Options = "{\"A\":\"O(1)\",\"B\":\"O(log n)\",\"C\":\"O(n)\",\"D\":\"O(n log n)\"}", Answer = "B", Difficulty = QuestionDifficulty.Easy, Score = 1.00m, CategoryId = 3004, IsVisible = true, IsActive = true, SortOrder = 150, Tags = "二分查找,复杂度", CreatedBy = "seed", CreatedTime = DateTime.Now },
            new() { Id = 4016, Type = QuestionType.FillInBlank, Title = "动态规划关键思想", Content = "动态规划的关键在于最优子结构与重叠子问题。对或错？", Answer = "对", Difficulty = QuestionDifficulty.Medium, Score = 3.00m, CategoryId = 3004, IsVisible = true, IsActive = true, SortOrder = 160, Tags = "DP,最优子结构", CreatedBy = "seed", CreatedTime = DateTime.Now },
            new() { Id = 4017, Type = QuestionType.Essay, Title = "贪心与 DP 的差异", Content = "请举例说明何时应使用贪心，何时应使用动态规划。", Answer = "贪心用于局部最优能推出全局最优场景；否则考虑 DP", Difficulty = QuestionDifficulty.Medium, Score = 3.00m, CategoryId = 3004, IsVisible = true, IsActive = true, SortOrder = 170, Tags = "贪心,DP", CreatedBy = "seed", CreatedTime = DateTime.Now },

            // 微积分基础 (3005)
            new() { Id = 4018, Type = QuestionType.SingleChoice, Title = "极限定义", Content = "函数极限的 ε-δ 定义表述正确的是：", Options = "{\"A\":\"任意ε>0存在δ>0使|x-a|<δ→|f(x)-L|<ε\",\"B\":\"相反\",\"C\":\"与导数定义相同\",\"D\":\"以上都不对\"}", Answer = "A", Difficulty = QuestionDifficulty.Easy, Score = 2.00m, CategoryId = 3005, IsVisible = true, IsActive = true, SortOrder = 100, Tags = "极限,ε-δ", CreatedBy = "seed", CreatedTime = DateTime.Now },
            new() { Id = 4019, Type = QuestionType.TrueFalse, Title = "导数几何意义", Content = "导数在几何上表示曲线在该点的切线斜率。", Answer = "对", Difficulty = QuestionDifficulty.Easy, Score = 1.00m, CategoryId = 3005, IsVisible = true, IsActive = true, SortOrder = 110, Tags = "导数,几何意义", CreatedBy = "seed", CreatedTime = DateTime.Now },
            new() { Id = 4020, Type = QuestionType.FillInBlank, Title = "不定积分与原函数", Content = "不定积分与原函数的关系为（填空）", Answer = "不定积分是原函数的全体", Difficulty = QuestionDifficulty.Easy, Score = 2.00m, CategoryId = 3005, IsVisible = true, IsActive = true, SortOrder = 120, Tags = "积分,原函数", CreatedBy = "seed", CreatedTime = DateTime.Now },
            new() { Id = 4021, Type = QuestionType.Essay, Title = "泰勒展开应用", Content = "请简述泰勒级数在近似计算中的应用，并举一例。", Answer = "以多项式逼近函数，如 e^x≈1+x+x^2/2!+…", Difficulty = QuestionDifficulty.Medium, Score = 3.00m, CategoryId = 3005, IsVisible = true, IsActive = true, SortOrder = 130, Tags = "泰勒级数,近似", CreatedBy = "seed", CreatedTime = DateTime.Now },

            // 线性代数基础 (3006)
            new() { Id = 4022, Type = QuestionType.MultipleChoice, Title = "行列式性质", Content = "下列关于行列式的叙述正确的是：", Options = "{\"A\":\"互换两行行列式变号\",\"B\":\"某行同乘k行列式同乘k\",\"C\":\"两行成比例则行列式为0\",\"D\":\"对角矩阵行列式为对角元乘积\"}", Answer = "A,B,C,D", Difficulty = QuestionDifficulty.Easy, Score = 2.00m, CategoryId = 3006, IsVisible = true, IsActive = true, SortOrder = 140, Tags = "行列式,性质", CreatedBy = "seed", CreatedTime = DateTime.Now },
            new() { Id = 4023, Type = QuestionType.TrueFalse, Title = "向量线性无关", Content = "若向量组仅有零解则线性无关。", Answer = "对", Difficulty = QuestionDifficulty.Easy, Score = 2.00m, CategoryId = 3006, IsVisible = true, IsActive = true, SortOrder = 150, Tags = "线性无关,秩", CreatedBy = "seed", CreatedTime = DateTime.Now },
            new() { Id = 4024, Type = QuestionType.TrueFalse, Title = "特征值与相似对角化", Content = "若矩阵可相似对角化，则必存在一组线性无关特征向量基。", Answer = "对", Difficulty = QuestionDifficulty.Medium, Score = 3.00m, CategoryId = 3006, IsVisible = true, IsActive = true, SortOrder = 160, Tags = "特征值,对角化", CreatedBy = "seed", CreatedTime = DateTime.Now },
            new() { Id = 4025, Type = QuestionType.Essay, Title = "最小二乘法思想", Content = "简述最小二乘法在线性回归中的几何意义。", Answer = "将样本点正交投影到列空间，残差最小", Difficulty = QuestionDifficulty.Hard, Score = 4.00m, CategoryId = 3006, IsVisible = true, IsActive = true, SortOrder = 170, Tags = "最小二乘,回归", CreatedBy = "seed", CreatedTime = DateTime.Now },

            // 更多题目 (补足到30条)
            new() { Id = 4026, Type = QuestionType.MultipleChoice, Title = "分页/分段/段页式", Content = "下列存储管理机制与其特点匹配正确的是：", Options = "{\"A\":\"分页-离散分配\",\"B\":\"分段-按逻辑模块\",\"C\":\"段页式-二级转换\",\"D\":\"分页-外部碎片多\"}", Answer = "A,B,C", Difficulty = QuestionDifficulty.Easy, Score = 2.00m, CategoryId = 3001, IsVisible = true, IsActive = true, SortOrder = 190, Tags = "分页,分段,段页式", CreatedBy = "seed", CreatedTime = DateTime.Now },
            new() { Id = 4027, Type = QuestionType.TrueFalse, Title = "三次握手/四次挥手", Content = "TCP 采用三次握手建立连接，四次挥手释放连接。", Answer = "对", Difficulty = QuestionDifficulty.Easy, Score = 1.00m, CategoryId = 3002, IsVisible = true, IsActive = true, SortOrder = 200, Tags = "TCP,握手,挥手", CreatedBy = "seed", CreatedTime = DateTime.Now },
            new() { Id = 4028, Type = QuestionType.MultipleChoice, Title = "哈夫曼编码", Content = "哈夫曼编码属于：", Options = "{\"A\":\"前缀码\",\"B\":\"定长码\",\"C\":\"变长码\",\"D\":\"最优前缀码\"}", Answer = "A,C,D", Difficulty = QuestionDifficulty.Medium, Score = 3.00m, CategoryId = 3004, IsVisible = true, IsActive = true, SortOrder = 210, Tags = "编码,哈夫曼", CreatedBy = "seed", CreatedTime = DateTime.Now },
            new() { Id = 4029, Type = QuestionType.TrueFalse, Title = "牛顿迭代法", Content = "牛顿迭代法可用于近似求解非线性方程零点（对/错）", Answer = "对", Difficulty = QuestionDifficulty.Medium, Score = 3.00m, CategoryId = 3005, IsVisible = true, IsActive = true, SortOrder = 220, Tags = "牛顿迭代,数值", CreatedBy = "seed", CreatedTime = DateTime.Now },
            new() { Id = 4030, Type = QuestionType.Essay, Title = "奇异值分解应用", Content = "简述 SVD 在降维或推荐系统中的应用。", Answer = "保留主成分/潜因子分解以降维或预测评分", Difficulty = QuestionDifficulty.Hard, Score = 4.00m, CategoryId = 3006, IsVisible = true, IsActive = true, SortOrder = 230, Tags = "SVD,降维,推荐", CreatedBy = "seed", CreatedTime = DateTime.Now },
        };
    }
}
