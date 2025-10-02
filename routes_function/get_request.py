from db.db_connections import init_db_conn
from flask import jsonify

def fetch_data(query, params=None):
    conn = init_db_conn()
    cursor = conn.cursor(dictionary=True)
    try:
        cursor.execute(query, params or ())
        results = cursor.fetchall()
        return results
    except Exception as e:
        return jsonify(f"Error: {e}")
    finally:
        conn.close()
        cursor.close()

def get_all_students():
    query = "SELECT student_number, fname, lname , course_name, course_desc FROM vw_student"
    return jsonify(fetch_data(query))
def get_courses():
    query = "SELECT course_name, cid FROM tbl_course"
    data = fetch_data(query)
    return jsonify(data)
