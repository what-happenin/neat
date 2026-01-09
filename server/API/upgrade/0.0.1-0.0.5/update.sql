-- 20251218：内置：找回密码邮件模板
-- Type: 1=邮件；CallIndex: manager_forgot_password
-- 占位符说明：
--   {Email}     收件人邮箱
--   {UserName}  用户名（若无则使用邮箱）
--   {ResetLink} 重置密码链接

IF NOT EXISTS (SELECT 1 FROM [dbo].[NotifyTemplates] WHERE [Type]=1 AND [CallIndex]=N'manager_forgot_password')
BEGIN
    INSERT INTO [dbo].[NotifyTemplates] ([Type], [CallIndex], [Title], [TemplateId], [Content], [IsSystem], [UpdateTime])
    VALUES
    (
        1,
        N'manager_forgot_password',
        N'重置密码',
        NULL,
        N'
    <p>您好，{UserName}（{Email}），您正在申请重置密码。</p>
    <p>请在有效期内点击以下链接完成重置：</p>
    <p><a href=''{ResetLink}'' target=''_blank''>{ResetLink}</a></p>
    <p>如果非本人操作，请忽略此邮件。</p>
    ',
        1,
        GETDATE()
    );
END