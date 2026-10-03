using Core.Constants;

namespace DataAccess.Seeders.System
{
    public partial class MenuSeeder
    {
        private static List<MenuNode> GetContentMenus()
        {
            var root = new MenuNode(200, "内容管理", "content_root", Permissions.Content.Root, "", "iconfont icon-list-txt", "home/index.vue", "", "Article", "show")
            {
                SortOrder = 20,
                IsSystem = true
            };

            // News (Channel 1)
            var news = new MenuNode(210, "新闻资讯", "news_root", Permissions.Article.News.View, "", "", "ParentView", "", "News", "show") { SortOrder = 10 };

            var newsList = new MenuNode(211, "内容列表", "news_list", Permissions.Article.News.View, "/article/list/1", "", "article/list.vue", "/article/list/:channelId", "News", "show,view,add,edit,delete,audit") { SortOrder = 10 };
            newsList.AddChild(new MenuNode(2111, "内容编辑", "news_edit", Permissions.Article.News.Edit, "/article/edit/1/:id?", "", "article/edit.vue", "/article/edit/:channelId/:id?", "News", "view,edit,add") { IsHidden = true, SortOrder = 10 });
            news.AddChild(newsList);

            var newsCat = new MenuNode(212, "栏目类别", "news_cat", Permissions.Article.News.Category.View, "/article/category/list/1", "", "article/category/list.vue", "/article/category/list/:channelId", "NewsCategory", "show,view,add,edit,delete") { SortOrder = 20 };
            newsCat.AddChild(new MenuNode(2121, "类别编辑", "news_cat_edit", Permissions.Article.News.Category.Edit, "/article/category/edit/1/:id?", "", "article/category/edit.vue", "/article/category/edit/:channelId/:id?", "NewsCategory", "view,edit,add") { IsHidden = true, SortOrder = 10 });
            news.AddChild(newsCat);

            var newsLabel = new MenuNode(213, "标签管理", "news_label", Permissions.Article.News.Label.View, "/article/label/list/1", "", "article/label/list.vue", "/article/label/list/:channelId", "NewsLabel", "show,view,add,edit,delete") { SortOrder = 30 };
            newsLabel.AddChild(new MenuNode(2131, "标签编辑", "news_label_edit", Permissions.Article.News.Label.Edit, "/article/label/edit/1/:id?", "", "article/label/edit.vue", "/article/label/edit/:channelId/:id?", "NewsLabel", "view,edit,add") { IsHidden = true, SortOrder = 10 });
            news.AddChild(newsLabel);

            news.AddChild(new MenuNode(214, "评论管理", "news_comment", Permissions.Article.News.Comment.View, "/article/comment/list/1", "", "article/comment/list.vue", "/article/comment/list/:channelId", "NewsComment", "show,view,delete,audit") { SortOrder = 40 });

            var newsContribute = new MenuNode(215, "投稿管理", "news_contribute", Permissions.Article.News.Contribute.View, "/article/contribute/list/1", "", "article/contribute/list.vue", "/article/contribute/list/:channelId", "NewsContribute", "show,view,edit,delete,audit") { SortOrder = 50 };
            newsContribute.AddChild(new MenuNode(2151, "投稿编辑", "news_contribute_edit", Permissions.Article.News.Contribute.Edit, "/article/contribute/edit/1/:id?", "", "article/contribute/edit.vue", "/article/contribute/edit/:channelId/:id?", "NewsContribute", "view,edit") { IsHidden = true, SortOrder = 10 });
            news.AddChild(newsContribute);

            root.AddChild(news);

            // Photo (Channel 2)
            var photo = new MenuNode(220, "图片分享", "photo_root", Permissions.Article.Photo.View, "", "", "ParentView", "", "Photo", "show") { SortOrder = 20 };

            var photoList = new MenuNode(221, "内容列表", "photo_list", Permissions.Article.Photo.View, "/article/list/2", "", "article/list.vue", "/article/list/:channelId", "Photo", "show,view,add,edit,delete,audit") { SortOrder = 10 };
            photoList.AddChild(new MenuNode(2211, "内容编辑", "photo_edit", Permissions.Article.Photo.Edit, "/article/edit/2/:id?", "", "article/edit.vue", "/article/edit/:channelId/:id?", "Photo", "view,edit,add") { IsHidden = true, SortOrder = 10 });
            photo.AddChild(photoList);

            var photoCat = new MenuNode(222, "栏目类别", "photo_cat", Permissions.Article.Photo.Category.View, "/article/category/list/2", "", "article/category/list.vue", "/article/category/list/:channelId", "PhotoCategory", "show,view,add,edit,delete") { SortOrder = 20 };
            photoCat.AddChild(new MenuNode(2221, "类别编辑", "photo_cat_edit", Permissions.Article.Photo.Category.Edit, "/article/category/edit/2/:id?", "", "article/category/edit.vue", "/article/category/edit/:channelId/:id?", "PhotoCategory", "view,edit,add") { IsHidden = true, SortOrder = 10 });
            photo.AddChild(photoCat);

            var photoLabel = new MenuNode(223, "标签管理", "photo_label", Permissions.Article.Photo.Label.View, "/article/label/list/2", "", "article/label/list.vue", "/article/label/list/:channelId", "PhotoLabel", "show,view,add,edit,delete") { SortOrder = 30 };
            photoLabel.AddChild(new MenuNode(2231, "标签编辑", "photo_label_edit", Permissions.Article.Photo.Label.Edit, "/article/label/edit/2/:id?", "", "article/label/edit.vue", "/article/label/edit/:channelId/:id?", "PhotoLabel", "view,edit,add") { IsHidden = true, SortOrder = 10 });
            photo.AddChild(photoLabel);

            photo.AddChild(new MenuNode(224, "评论管理", "photo_comment", Permissions.Article.Photo.Comment.View, "/article/comment/list/2", "", "article/comment/list.vue", "/article/comment/list/:channelId", "PhotoComment", "show,view,delete,audit") { SortOrder = 40 });

            var photoContribute = new MenuNode(225, "投稿管理", "photo_contribute", Permissions.Article.Photo.Contribute.View, "/article/contribute/list/2", "", "article/contribute/list.vue", "/article/contribute/list/:channelId", "PhotoContribute", "show,view,edit,delete,audit") { SortOrder = 50 };
            photoContribute.AddChild(new MenuNode(2251, "投稿编辑", "photo_contribute_edit", Permissions.Article.Photo.Contribute.Edit, "/article/contribute/edit/2/:id?", "", "article/contribute/edit.vue", "/article/contribute/edit/:channelId/:id?", "PhotoContribute", "view,edit") { IsHidden = true, SortOrder = 10 });
            photo.AddChild(photoContribute);

            root.AddChild(photo);

            // Video (Channel 3)
            var video = new MenuNode(230, "视频中心", "video_root", Permissions.Article.Video.View, "", "", "ParentView", "", "Video", "show") { SortOrder = 30 };

            var videoList = new MenuNode(231, "内容列表", "video_list", Permissions.Article.Video.View, "/article/list/3", "", "article/list.vue", "/article/list/:channelId", "Video", "show,view,add,edit,delete,audit") { SortOrder = 10 };
            videoList.AddChild(new MenuNode(2311, "内容编辑", "video_edit", Permissions.Article.Video.Edit, "/article/edit/3/:id?", "", "article/edit.vue", "/article/edit/:channelId/:id?", "Video", "view,edit,add") { IsHidden = true, SortOrder = 10 });
            video.AddChild(videoList);

            var videoCat = new MenuNode(232, "栏目类别", "video_cat", Permissions.Article.Video.Category.View, "/article/category/list/3", "", "article/category/list.vue", "/article/category/list/:channelId", "VideoCategory", "show,view,add,edit,delete") { SortOrder = 20 };
            videoCat.AddChild(new MenuNode(2321, "类别编辑", "video_cat_edit", Permissions.Article.Video.Category.Edit, "/article/category/edit/3/:id?", "", "article/category/edit.vue", "/article/category/edit/:channelId/:id?", "VideoCategory", "view,edit,add") { IsHidden = true, SortOrder = 10 });
            video.AddChild(videoCat);

            var videoLabel = new MenuNode(233, "标签管理", "video_label", Permissions.Article.Video.Label.View, "/article/label/list/3", "", "article/label/list.vue", "/article/label/list/:channelId", "VideoLabel", "show,view,add,edit,delete") { SortOrder = 30 };
            videoLabel.AddChild(new MenuNode(2331, "标签编辑", "video_label_edit", Permissions.Article.Video.Label.Edit, "/article/label/edit/3/:id?", "", "article/label/edit.vue", "/article/label/edit/:channelId/:id?", "VideoLabel", "view,edit,add") { IsHidden = true, SortOrder = 10 });
            video.AddChild(videoLabel);

            video.AddChild(new MenuNode(234, "评论管理", "video_comment", Permissions.Article.Video.Comment.View, "/article/comment/list/3", "", "article/comment/list.vue", "/article/comment/list/:channelId", "VideoComment", "show,view,delete,audit") { SortOrder = 40 });

            var videoContribute = new MenuNode(235, "投稿管理", "video_contribute", Permissions.Article.Video.Contribute.View, "/article/contribute/list/3", "", "article/contribute/list.vue", "/article/contribute/list/:channelId", "VideoContribute", "show,view,edit,delete,audit") { SortOrder = 50 };
            videoContribute.AddChild(new MenuNode(2351, "投稿编辑", "video_contribute_edit", Permissions.Article.Video.Contribute.Edit, "/article/contribute/edit/3/:id?", "", "article/contribute/edit.vue", "/article/contribute/edit/:channelId/:id?", "VideoContribute", "view,edit") { IsHidden = true, SortOrder = 10 });
            video.AddChild(videoContribute);

            root.AddChild(video);

            // Download (Channel 4)
            var down = new MenuNode(240, "资源下载", "down_root", Permissions.Article.Down.View, "", "", "ParentView", "", "Down", "show") { SortOrder = 40 };

            var downList = new MenuNode(241, "内容列表", "down_list", Permissions.Article.Down.View, "/article/list/4", "", "article/list.vue", "/article/list/:channelId", "Down", "show,view,add,edit,delete,audit") { SortOrder = 10 };
            downList.AddChild(new MenuNode(2411, "内容编辑", "down_edit", Permissions.Article.Down.Edit, "/article/edit/4/:id?", "", "article/edit.vue", "/article/edit/:channelId/:id?", "Down", "view,edit,add") { IsHidden = true, SortOrder = 10 });
            down.AddChild(downList);

            var downCat = new MenuNode(242, "栏目类别", "down_cat", Permissions.Article.Down.Category.View, "/article/category/list/4", "", "article/category/list.vue", "/article/category/list/:channelId", "DownCategory", "show,view,add,edit,delete") { SortOrder = 20 };
            downCat.AddChild(new MenuNode(2421, "类别编辑", "down_cat_edit", Permissions.Article.Down.Category.Edit, "/article/category/edit/4/:id?", "", "article/category/edit.vue", "/article/category/edit/:channelId/:id?", "DownCategory", "view,edit,add") { IsHidden = true, SortOrder = 10 });
            down.AddChild(downCat);

            var downLabel = new MenuNode(243, "标签管理", "down_label", Permissions.Article.Down.Label.View, "/article/label/list/4", "", "article/label/list.vue", "/article/label/list/:channelId", "DownLabel", "show,view,add,edit,delete") { SortOrder = 30 };
            downLabel.AddChild(new MenuNode(2431, "标签编辑", "down_label_edit", Permissions.Article.Down.Label.Edit, "/article/label/edit/4/:id?", "", "article/label/edit.vue", "/article/label/edit/:channelId/:id?", "DownLabel", "view,edit,add") { IsHidden = true, SortOrder = 10 });
            down.AddChild(downLabel);

            down.AddChild(new MenuNode(244, "评论管理", "down_comment", Permissions.Article.Down.Comment.View, "/article/comment/list/4", "", "article/comment/list.vue", "/article/comment/list/:channelId", "DownComment", "show,view,delete,audit") { SortOrder = 40 });

            var downContribute = new MenuNode(245, "投稿管理", "down_contribute", Permissions.Article.Down.Contribute.View, "/article/contribute/list/4", "", "article/contribute/list.vue", "/article/contribute/list/:channelId", "DownContribute", "show,view,edit,delete,audit") { SortOrder = 50 };
            downContribute.AddChild(new MenuNode(2451, "投稿编辑", "down_contribute_edit", Permissions.Article.Down.Contribute.Edit, "/article/contribute/edit/4/:id?", "", "article/contribute/edit.vue", "/article/contribute/edit/:channelId/:id?", "DownContribute", "view,edit") { IsHidden = true, SortOrder = 10 });
            down.AddChild(downContribute);

            root.AddChild(down);

            return new List<MenuNode> { root };
        }
    }
}
