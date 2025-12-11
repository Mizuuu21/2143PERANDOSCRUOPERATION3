-- Insert a test user for login
-- Username: John, Password: password123
INSERT INTO [2143PERANDOSUSER] (FNAME, LNAME, MNAME, PASSWORD)
VALUES ('Christian Jake', 'Perandos', 'A', 'password123');

-- Insert sample courses
INSERT INTO [2143PERANDOSCOURSE] (DESCRIPTION)
VALUES 
('Bachelor of Science in Computer Science'),
('Bachelor of Science in Information Technology'),
('Bachelor of Science in Business Administration'),
('Bachelor of Arts in Psychology'),
('Bachelor of Science in Engineering');

-- Insert sample students
INSERT INTO [2143PERANDOSSTUDENT] (FNAME, LNAME, MNAME, BDAY, GENDER, COURSEID)
VALUES 
('Alice', 'Smith', 'B', '2003-03-15', 'Female', 1),
('Bob', 'Johnson', 'C', '2002-07-22', 'Male', 1),
('Charlie', 'Williams', 'D', '2003-11-30', 'Male', 2),
('Diana', 'Brown', 'E', '2002-05-10', 'Female', 2),
('Eve', 'Davis', 'F', '2003-01-25', 'Female', 3),
('Frank', 'Miller', 'G', '2002-09-18', 'Male', 3),
('Grace', 'Wilson', 'H', '2003-06-05', 'Female', 4),
('Henry', 'Moore', 'I', '2002-12-12', 'Male', 4),
('Ivy', 'Taylor', 'J', '2003-08-08', 'Female', 5),
('Jack', 'Anderson', 'K', '2002-04-20', 'Male', 5);
