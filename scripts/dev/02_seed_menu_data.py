import json
import os
import pyodbc

# Database Connection Configuration
# NOTE: Update these credentials as needed or use environment variables
DB_SERVER = 'localhost'
DB_NAME = 'neat_db'  # Replace with actual DB name
DB_USER = 'sa'
DB_PASSWORD = 'your_password' # Replace with actual password
# Use Trusted Connection if possible
CONNECTION_STRING = f'DRIVER={{ODBC Driver 17 for SQL Server}};SERVER={DB_SERVER};DATABASE={DB_NAME};Trusted_Connection=yes;'

def seed_menu_data():
    """
    Reads menu_data.json and seeds the ManagerMenus table.
    """
    json_path = os.path.join(os.path.dirname(__file__), 'menu_data.json')
    
    if not os.path.exists(json_path):
        print(f"Error: {json_path} not found.")
        return

    with open(json_path, 'r', encoding='utf-8') as f:
        menus = json.load(f)

    try:
        conn = pyodbc.connect(CONNECTION_STRING)
        cursor = conn.cursor()

        print("Connected to database.")

        # Optional: Truncate table?
        # print("Truncating ManagerMenus table...")
        # cursor.execute("TRUNCATE TABLE ManagerMenus") 
        # CAUTION: Truncate might fail due to foreign keys. Delete is safer but slower.
        
        # We will use MERGE or simple INSERT/UPDATE logic.
        # Here we use a simple loop.

        for menu in menus:
            # Check if exists
            cursor.execute("SELECT Id FROM ManagerMenus WHERE Id = ?", menu['id'])
            row = cursor.fetchone()

            # Mapping JSON fields to DB columns
            # JSON: id, parentId, name, title, iconUrl, sortOrder, routerPath, component, isVisible, permission
            # DB: Id, ParentId, Code (Name), Name (Title), Icon (IconUrl), SortOrder, RouterPath, Component, IsActive (isVisible), Permission
            
            is_active = 1 if menu['isVisible'] else 0
            
            if row:
                print(f"Updating menu {menu['id']} - {menu['title']}")
                cursor.execute("""
                    UPDATE ManagerMenus 
                    SET ParentId = ?, Code = ?, Name = ?, Icon = ?, SortOrder = ?, 
                        RouterPath = ?, Component = ?, IsActive = ?, Permission = ?,
                        LastUpdateTime = GETDATE()
                    WHERE Id = ?
                """, (
                    menu['parentId'], menu['name'], menu['title'], menu['iconUrl'], menu['sortOrder'],
                    menu['routerPath'], menu['component'], is_active, menu['permission'],
                    menu['id']
                ))
            else:
                print(f"Inserting menu {menu['id']} - {menu['title']}")
                # We need to enable IDENTITY_INSERT if we want to force IDs
                cursor.execute("SET IDENTITY_INSERT ManagerMenus ON")
                cursor.execute("""
                    INSERT INTO ManagerMenus (Id, ParentId, Code, Name, Icon, SortOrder, RouterPath, Component, IsActive, Permission, CreatedTime, IsSystem, IsDeleted)
                    VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, ?, GETDATE(), 1, 0)
                """, (
                    menu['id'], menu['parentId'], menu['name'], menu['title'], menu['iconUrl'], menu['sortOrder'],
                    menu['routerPath'], menu['component'], is_active, menu['permission']
                ))
                cursor.execute("SET IDENTITY_INSERT ManagerMenus OFF")

        conn.commit()
        print("Menu seeding completed successfully.")

    except Exception as e:
        print(f"Error: {e}")
    finally:
        if 'conn' in locals():
            conn.close()

if __name__ == "__main__":
    print("Starting Menu Seeding Script...")
    print("Note: Ensure 'menu_data.json' is in the same directory.")
    print("Note: Update CONNECTION_STRING in the script before running.")
    # seed_menu_data()
    print("Script is ready. Uncomment 'seed_menu_data()' to run.")
