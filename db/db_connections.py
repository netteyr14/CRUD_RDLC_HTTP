from mysql.connector import connect, Error

db0 = {
    'host': 'localhost',
    'user': 'root',
    'password': 'Ambin123456123456',
    'database': 'db_regis',
    'charset': 'utf8'
}

def init_db_conn():
    global conn
    try:
        conn = connect(**db0)
        return conn
    except Error as e:
        print(f"Error: {e}")
        return None