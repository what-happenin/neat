using System.Collections.Generic;
using Common.Constants;

namespace DBFactory.Seeders.System
{
    public partial class MenuSeeder
    {
        private static List<MenuNode> GetAssessmentMenus()
        {
            var root = new MenuNode(500, "测评中心", "testing_root", Permissions.Testing.Root, "", "iconfont icon-order-full", "home/index.vue", "", "Testing", "show")
            {
                SortId = 50, IsSystem = false
            };

            root.AddChild(new MenuNode(510, "题库管理", "question_bank", Permissions.Testing.Question.View, "/testing/question/list", "", "testing/question/list.vue", "/testing/question/list", "Question", "show,view,add,edit,audit,delete") { SortId = 10 });
            root.AddChild(new MenuNode(515, "题库分类", "question_cat", Permissions.Testing.Category.View, "/testing/question/category/list", "", "testing/category/list.vue", "/testing/question/category/list", "QuestionCategory", "show,view,add,edit,delete") { SortId = 15 });
            root.AddChild(new MenuNode(520, "试卷管理", "paper_manage", Permissions.Testing.Paper.View, "/testing/paper/list", "", "testing/paper/list.vue", "/testing/paper/list", "TestPaper", "show,view,add,edit,audit,delete") { SortId = 20 });
            root.AddChild(new MenuNode(530, "测验管理", "quiz_manage", Permissions.Testing.Quiz.View, "/testing/quiz/list", "", "testing/quiz/list.vue", "/testing/quiz/list", "Quiz", "show,view,add,edit,delete") { SortId = 30 });
            root.AddChild(new MenuNode(540, "答卷记录", "answer_sheet", Permissions.Testing.AnswerSheet.View, "/testing/answersheet/list", "", "testing/answersheet/list.vue", "/testing/answersheet/list", "AnswerSheet", "show,view,delete") { SortId = 40 });

            return new List<MenuNode> { root };
        }
    }
}
