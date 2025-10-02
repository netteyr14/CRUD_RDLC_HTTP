from flask import Flask, request
from routes_function.get_request import get_all_students, get_courses
from routes_function.post_request import post_student
from routes_function.put_request import update_student
app = Flask(__name__)

@app.route('/route_get_students', methods=['GET'])
def route_get_students():
    return get_all_students()
@app.route('/route_get_courses', methods=['GET'])
def route_get_courses():
    return get_courses()

@app.route('/route_post_student', methods=['POST'])
def route_post_student():
    stud_info = request.json
    return post_student(stud_info)

@app.route('/route_put_student', methods=['PUT'])
def route_put_student():
    stud_info = request.json
    return update_student(stud_info)

if __name__ == "__main__":
    app.run(debug=True, host="0.0.0.0")