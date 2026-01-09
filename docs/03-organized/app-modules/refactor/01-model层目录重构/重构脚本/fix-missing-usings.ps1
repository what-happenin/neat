
$TypeToNamespace = @{
    # Abstractions
    "BaseParameter" = "Model.Abstractions.Dtos";
    "PageParameter" = "Model.Abstractions.Dtos";

    # Entities - Apply
    "AdvertBanners" = "Model.Entities.Apply";
    "Adverts" = "Model.Entities.Apply";
    "Feedbacks" = "Model.Entities.Apply";
    "Links" = "Model.Entities.Apply";

    # Entities - Article
    "ArticleAlbums" = "Model.Entities.Article";
    "ArticleAttachs" = "Model.Entities.Article";
    "ArticleCategoryRelations" = "Model.Entities.Article";
    "ArticleCategorys" = "Model.Entities.Article";
    "ArticleComments" = "Model.Entities.Article";
    "ArticleContributes" = "Model.Entities.Article";
    "ArticleFieldValues" = "Model.Entities.Article";
    "ArticleGroups" = "Model.Entities.Article";
    "ArticleLabelRelations" = "Model.Entities.Article";
    "ArticleLabels" = "Model.Entities.Article";
    "ArticleLikes" = "Model.Entities.Article";
    "Articles" = "Model.Entities.Article";

    # Entities - Learning
    "Chapter" = "Model.Entities.Learning";
    "Content" = "Model.Entities.Learning";
    "Course" = "Model.Entities.Learning";
    "CourseCategory" = "Model.Entities.Learning";
    "Resource" = "Model.Entities.Learning";
    "Work" = "Model.Entities.Learning";

    # Entities - Manager
    "Managers" = "Model.Entities.Manager";
    "ManagerLogs" = "Model.Entities.Manager";
    "ManagerMenus" = "Model.Entities.Manager";
    "ManagerRoles" = "Model.Entities.Manager";

    # Entities - Member
    "Members" = "Model.Entities.Member";
    "MemberGroups" = "Model.Entities.Member";
    "MemberAttachRecords" = "Model.Entities.Member";
    "MemberBalanceRecords" = "Model.Entities.Member";
    "MemberMessages" = "Model.Entities.Member";
    "MemberPointRecords" = "Model.Entities.Member";
    "MemberRecharges" = "Model.Entities.Member";

    # Entities - Order
    "OrderPayments" = "Model.Entities.Order";

    # Entities - System
    "ApplicationUser" = "Model.Entities.System";
    "Areas" = "Model.Entities.System";
    "FileAsset" = "Model.Entities.System";
    "NotifyTemplates" = "Model.Entities.System";
    "Payments" = "Model.Entities.System";
    "SiteChannels" = "Model.Entities.System";
    "SiteDomains" = "Model.Entities.System";
    "SiteMenus" = "Model.Entities.System";
    "SiteOAuthLogins" = "Model.Entities.System";
    "SiteOAuths" = "Model.Entities.System";
    "SitePayments" = "Model.Entities.System";
    "Sites" = "Model.Entities.System";
    "SmsMessage" = "Model.Entities.System";
    "SysConfig" = "Model.Entities.System";

    # Entities - Testing
    "AnswerSheet" = "Model.Entities.Testing";
    "Question" = "Model.Entities.Testing";
    "QuestionBank" = "Model.Entities.Testing";
    "Quiz" = "Model.Entities.Testing";
    "TestPaper" = "Model.Entities.Testing";

    # Dtos - Login
    "VerifyCode" = "Model.Dtos.Login";

    # Dtos - Member
    "MemberRechargesDto" = "Model.Dtos.Member";
}

$files = Get-ChildItem -Path "c:\Users\hongj\source\my-projects\edua\server\Model" -Recurse -Filter "*.cs"

foreach ($file in $files) {
    $content = [System.IO.File]::ReadAllText($file.FullName)
    $lines = [System.IO.File]::ReadAllLines($file.FullName)
    $newLines = [System.Collections.Generic.List[string]]::new($lines)
    $modified = $false
    $currentNamespace = ""
    
    # Find current namespace
    if ($content -match "namespace\s+([\w\.]+)") {
        $currentNamespace = $matches[1]
    }

    # Collect existing usings
    $existingUsings = @()
    foreach ($line in $lines) {
        if ($line -match "^\s*using\s+([\w\.]+);") {
            $existingUsings += $matches[1]
        }
    }

    $usingsToAdd = @()

    foreach ($key in $TypeToNamespace.Keys) {
        $targetNamespace = $TypeToNamespace[$key]
        
        # Skip if already in current namespace
        if ($currentNamespace -eq $targetNamespace) { continue }
        
        # Skip if already used
        if ($existingUsings -contains $targetNamespace) { continue }
        
        # Check if type is used in file
        # Regex: boundary + type + boundary
        if ($content -match "\b$key\b") {
            if ($usingsToAdd -notcontains $targetNamespace) {
                $usingsToAdd += $targetNamespace
            }
        }
    }

    if ($usingsToAdd.Count -gt 0) {
        Write-Host "Adding usings to $($file.Name): $($usingsToAdd -join ', ')"
        
        # Insert usings after the last system using or at the top
        $insertIndex = 0
        $lastUsingIndex = -1
        
        for ($i = 0; $i -lt $newLines.Count; $i++) {
            if ($newLines[$i] -match "^\s*using") {
                $lastUsingIndex = $i
            }
        }

        if ($lastUsingIndex -ne -1) {
            $insertIndex = $lastUsingIndex + 1
        }

        foreach ($ns in $usingsToAdd) {
            $newLines.Insert($insertIndex, "using $ns;")
            $insertIndex++
        }
        
        [System.IO.File]::WriteAllLines($file.FullName, $newLines)
    }
}
