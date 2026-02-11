/*
==============================================================================
Script Name: clean_seed_data.sql
Description: Cleans up text seed data (Articles, Categories, etc.) while preserving
             system configuration and user data.
Usage: Run this script in SSMS or Azure Data Studio.
==============================================================================
*/

USE [neat_prod]; -- Ensure you are using the correct database
GO

PRINT 'Starting Cleanup Process...';

-- 1. Disable foreign key constraints to allow deleting referenced data
PRINT 'Disabling foreign key constraints...';
EXEC sp_msforeachtable "ALTER TABLE ? NOCHECK CONSTRAINT all";
GO

-- 2. Clean Content Data
PRINT 'Cleaning Content Data...';

-- Delete data from child tables first (good practice even with NOCHECK)
-- Based on schema 'article'
DELETE FROM [article].[CommentLike];
DELETE FROM [article].[Comment];
DELETE FROM [article].[Contribute];
DELETE FROM [article].[Attach];
DELETE FROM [article].[LabelRelation];
DELETE FROM [article].[Label];
DELETE FROM [article].[CategoryRelation];
DELETE FROM [article].[FieldValue];
DELETE FROM [article].[Group];
DELETE FROM [article].[Like];
DELETE FROM [article].[Album];

-- Delete main content tables
DELETE FROM [article].[Article];
DELETE FROM [article].[Category];

-- 3. Reset Identity Seeds (Optional)
-- This ensures new IDs start from 1 again
PRINT 'Resetting Identity Seeds...';
-- Check if tables exist before reseeding to avoid errors if they are empty/truncated
IF EXISTS (SELECT * FROM sys.tables WHERE name = 'Article' AND schema_id = SCHEMA_ID('article'))
    DBCC CHECKIDENT ('[article].[Article]', RESEED, 0);

IF EXISTS (SELECT * FROM sys.tables WHERE name = 'Category' AND schema_id = SCHEMA_ID('article'))
    DBCC CHECKIDENT ('[article].[Category]', RESEED, 0);
GO

-- 4. Re-enable foreign key constraints
PRINT 'Re-enabling foreign key constraints...';
EXEC sp_msforeachtable "ALTER TABLE ? WITH CHECK CHECK CONSTRAINT all";
GO

PRINT 'Cleanup Complete. All article data has been removed.';
GO
