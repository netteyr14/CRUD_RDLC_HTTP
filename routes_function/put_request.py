from db.db_connections import init_db_conn
from flask import jsonify

def put_data(query, params=None):
    conn = init_db_conn()
    cursor = conn.cursor(dictionary=True)
    try:
        cursor.execute(query, params or ())
        conn.commit()
        return jsonify("Update Successful")
    except Exception as e:
        return jsonify(f"Error: {e}")
    finally:
        conn.close()
        cursor.close()

def update_student(stud_info):
    query = "update tbl_student set stud_num=%s, fname=%s, lname=%s, course_id=%s where stud_num=%s"
    params = (
        stud_info.get('stud_num'),
        stud_info.get('fname'),
        stud_info.get('lname'),
        stud_info.get('course_id'),
        stud_info.get('stud_num')
    )
    return put_data(query, params)