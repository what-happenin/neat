# Restore Structure and Fix Namespaces
$projectRoot = "c:\Users\hongj\source\my-projects\edua\server"
$modelRoot = "$projectRoot\Model"

Write-Host "Restoring Directory Structure and Fixing Namespaces..."

function Move-And-Fix-Namespace {
    param (
        [string]$FileName,
        [string]$TargetSubFolder, # e.g. "Apply"
        [string]$Type # "Entities" or "Dtos"
    )
    
    $rootPath = "$script:modelRoot\$Type"
    $targetPath = "$rootPath\$TargetSubFolder"
    
    # Ensure target dir exists
    if (!(Test-Path $targetPath)) {
        New-Item -ItemType Directory -Path $targetPath -Force | Out-Null
    }
    
    # Find file in root or subfolders
    $file = Get-ChildItem -Path $rootPath -Filter $FileName -Recurse | Select-Object -First 1
    
    if ($file) {
        # Move if not already in target
        if ($file.Directory.Name -ne $TargetSubFolder) {
            Move-Item $file.FullName $targetPath -Force
            Write-Host "Moved $FileName to $Type/$TargetSubFolder"
            
            # Update Namespace
            $newNamespace = "Model.$Type.$TargetSubFolder"
            # Logic to replace namespace
            # We look for "namespace Model.Dtos" or "namespace Model.Entities" (without subfolder)
            # Or even incorrect ones.
            # Safest is to replace the namespace line if it matches the generic one.
            
            $content = [System.IO.File]::ReadAllText("$targetPath\$FileName", [System.Text.Encoding]::UTF8)
            
            # Regex to find namespace
            # If namespace is "Model.Dtos" or "Model.Entities", append subfolder.
            # If namespace is already correct, do nothing.
            
            if ($content -match "namespace Model\.$Type\s*[;{]") {
                 $content = $content -replace "namespace Model\.$Type", "namespace $newNamespace"
                 [System.IO.File]::WriteAllText("$targetPath\$FileName", $content, [System.Text.Encoding]::UTF8)
                 Write-Host "  Updated namespace to $newNamespace"
            }
        }
    }
}

# --- ENTITIES ---
$entitiesMap = @{
    "Apply" = @("AdvertBanners.cs", "Adverts.cs", "Feedbacks.cs", "Links.cs");
    "Article" = @("ArticleAlbums.cs", "ArticleAttachs.cs", "ArticleCategoryRelations.cs", "ArticleCategorys.cs", "ArticleCommentLikes.cs", "ArticleComments.cs", "ArticleContributes.cs", "ArticleFieldValues.cs", "ArticleGroups.cs", "ArticleLabelRelations.cs", "ArticleLabels.cs", "ArticleLikes.cs", "Articles.cs");
    "Learning" = @("Chapter.cs", "Content.cs", "Course.cs", "CourseCategory.cs", "CourseResourceMap.cs", "Resource.cs", "Work.cs", "WorkReview.cs", "WorkSubmit.cs", "WorkTpl.cs");
    "Manager" = @("ClassInfo.cs", "ManagerClass.cs", "ManagerLogs.cs", "ManagerMenuModels.cs", "ManagerMenus.cs", "Managers.cs", "School.cs");
    "Member" = @("MemberAttachRecords.cs", "MemberBalanceRecords.cs", "MemberGroups.cs", "MemberMessages.cs", "MemberPointRecords.cs", "MemberRecharges.cs", "Members.cs");
    "Order" = @("OrderPayments.cs");
    "System" = @("ApplicationUser.cs", "Areas.cs", "FileAsset.cs", "Job.cs", "JobItem.cs", "NotifyTemplates.cs", "Payments.cs", "Platform.cs", "PlatformAddress.cs", "RolePermission.cs", "SiteChannelFields.cs", "SiteChannels.cs", "SiteDomains.cs", "SiteMenus.cs", "SiteOAuthLogins.cs", "SiteOAuths.cs", "SitePayments.cs", "Sites.cs", "SysConfig.cs");
    "Testing" = @("AnswerSheet.cs", "AnswerSheetItem.cs", "AnswerSheetItemlScore.cs", "AnswerSheetScore.cs", "ExamModifyTime.cs", "Examinee.cs", "Question.cs", "QuestionBank.cs", "QuestionCategory.cs", "Quiz.cs", "QuizJudge.cs", "TestPaper.cs", "TestPaperQuestion.cs", "TestPaperSection.cs", "TestPaperStrategy.cs");
}

foreach ($key in $entitiesMap.Keys) {
    foreach ($file in $entitiesMap[$key]) {
        Move-And-Fix-Namespace $file $key "Entities"
    }
}

# --- DTOS ---
$dtosMap = @{
    "Apply" = @("AdvertBannersDto.cs", "AdvertsDto.cs", "FeedbacksDto.cs", "LinksDto.cs", "LinkParameter.cs");
    "Article" = @("ArticleAlbumsDto.cs", "ArticleAttachsDto.cs", "ArticleCategoryRelationsDto.cs", "ArticleCategorysDto.cs", "ArticleCommentsDto.cs", "ArticleContributeFieldsDto.cs", "ArticleContributesDto.cs", "ArticleFieldValuesDto.cs", "ArticleGroupsDto.cs", "ArticleLabelRelationsDto.cs", "ArticleLabelsDto.cs", "ArticleLikesDto.cs", "ArticlesDto.cs", "ArticleParameter.cs");
    "Common" = @("OptionDto.cs", "OptionTreeDto.cs", "OptionsResult.cs");
    "Config" = @("CacheSettingsDto.cs", "MemberConfigDto.cs", "SysConfigDto.cs", "UploadConfigDto.cs", "ReportParameter.cs", "UploadParameter.cs");
    "Learning" = @("ChapterDto.cs", "ContentDto.cs", "CourseCategoryDto.cs", "CourseDto.cs", "ResourceDto.cs", "CourseParameter.cs");
    "Login" = @("LoginDto.cs", "LoginOAuthDto.cs", "LoginPhoneDto.cs", "PasswordDto.cs", "RegisterDto.cs", "Tokens.cs", "VerifyCode.cs");
    "Manager" = @("AccountDtos.cs", "ManagerImportDto.cs", "ManagerLogsDto.cs", "ManagerMenusDto.cs", "ManagerParameter.cs", "ManagerRolesDto.cs", "ManagersDto.cs", "ManagerLogParameter.cs");
    "Member" = @("MemberAttachRecordsDto.cs", "MemberBalanceRecordsDto.cs", "MemberGroupsDto.cs", "MemberMessagesDto.cs", "MemberPointRecordsDto.cs", "MemberRechargesDto.cs", "MembersDto.cs", "MemberParameter.cs", "GroupParameter.cs");
    "Order" = @("OrderPaymentsDto.cs");
    "System" = @("AreasDto.cs", "FileAssetDtos.cs", "FileDto.cs", "NotifyTemplatesDto.cs", "PaymentsDto.cs", "QoJobDtos.cs", "RealtimeDto.cs", "SiteChannelFieldsDto.cs", "SiteChannelsDto.cs", "SiteDomainsDto.cs", "SiteMenusDto.cs", "SiteOAuthLoginsDto.cs", "SiteOAuthsDto.cs", "SitePaymentsDto.cs", "SitesDto.cs", "SmsMessageDto.cs", "PaymentParameter.cs", "OAuthParameter.cs");
    "Testing" = @("AnswerSheetDto.cs", "AnswerSheetItemDto.cs", "QoDto.cs", "QuestionBankDto.cs", "QuestionCategoryDto.cs", "QuestionDto.cs", "QuizDto.cs", "TestPaperDto.cs", "TestPaperQuestionDto.cs", "QuestionBankParameter.cs");
}

foreach ($key in $dtosMap.Keys) {
    foreach ($file in $dtosMap[$key]) {
        Move-And-Fix-Namespace $file $key "Dtos"
    }
}

Write-Host "Restoration Complete!"
