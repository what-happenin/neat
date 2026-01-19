using System.Collections.Generic;
using Common.Constants;

namespace DBFactory.Seeders.System
{
    public partial class MenuSeeder
    {
        private static List<MenuNode> GetLearningMenus()
        {
            var root = new MenuNode(400, "在线学习", "learning_root", Permissions.Learning.Root, "", "iconfont icon-list-txt", "home/index.vue", "", "Learning", "show")
            {
                SortId = 40, IsSystem = false
            };

            root.AddChild(new MenuNode(410, "课程管理", "course_manage", Permissions.Learning.Course.View, "/learning/course/list", "", "learning/course/list.vue", "/learning/course/list", "Course", "show,view,add,edit,audit,delete") { SortId = 10 });
            root.AddChild(new MenuNode(420, "课程分类", "course_cat", Permissions.Learning.Category.View, "/learning/category/list", "", "learning/category/list.vue", "/learning/category/list", "CourseCategory", "show,view,add,edit,delete") { SortId = 20 });
            root.AddChild(new MenuNode(430, "资源管理", "course_resource", Permissions.Learning.Resource.View, "/learning/resource/list", "", "learning/resource/list.vue", "/learning/resource/list", "Resource", "show,view,add,edit,delete") { SortId = 30 });
            root.AddChild(new MenuNode(440, "内容管理", "course_content", Permissions.Learning.Content.View, "/learning/content/list", "", "learning/content/list.vue", "/learning/content/list", "Content", "show,view,add,edit,delete") { SortId = 40 });
            root.AddChild(new MenuNode(450, "章节管理", "course_chapter", Permissions.Learning.Chapter.View, "/learning/chapter/list", "", "learning/chapter/list.vue", "/learning/chapter/list", "Chapter", "show,view,add,edit,delete") { SortId = 50 });

            return new List<MenuNode> { root };
        }
    }
}
