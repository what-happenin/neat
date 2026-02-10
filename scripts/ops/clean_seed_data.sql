/*
==============================================================================
Script Name: clean_seed_data.sql
Description: Cleans up text seed data (Articles, Categories, etc.) while preserving
             system configuration and user data.
Usage: Run this script in SSMS or Azure Data Studio.
==============================================================================
*/

USE [DataOrg]; -- Ensure you are using the correct database
GO

PRINT 'Starting Cleanup Process...';

-- 1. Disable foreign key constraints to allow deleting referenced data
PRINT 'Disabling foreign key constraints...';
EXEC sp_msforeachtable "ALTER TABLE ? NOCHECK CONSTRAINT all";
GO

-- 2. Clean Content Data
PRINT 'Cleaning Content Data...';

-- Delete data from child tables first (good practice even with NOCHECK)
DELETE FROM [ArticleComments];
DELETE FROM [ArticleContributes];
DELETE FROM [ArticleDownloads];
DELETE FROM [ArticleLabels];

-- Delete main content tables
DELETE FROM [Articles];
DELETE FROM [ArticleCategories];

-- 3. Reset Identity Seeds (Optional)
-- This ensures new IDs start from 1 again
PRINT 'Resetting Identity Seeds...';
DBCC CHECKIDENT ('[Articles]', RESEED, 0);
DBCC CHECKIDENT ('[ArticleCategories]', RESEED, 0);
GO

-- 4. Re-enable foreign key constraints
PRINT 'Re-enabling foreign key constraints...';
EXEC sp_msforeachtable "ALTER TABLE ? WITH CHECK CHECK CONSTRAINT all";
GO

PRINT 'Cleanup Complete. All article data has been removed.';
GO
