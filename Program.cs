// Student GPA Calculator that will help calculate students' overall Grade Point Average


// Multiply the grade value for a course by the number of credit hours for that course.
// Do this for each course, then add these results together.
// Divide the resulting sum by the total number of credit hours.

// Review the following letter grade numeric equivalent values A = 4 grade points B = 3 grade points



// Student: Sophia Johnson

// Course          Grade   Credit Hours	
// English 101         4       3
// Algebra 101         3       3
// Biology 101         3       4
// Computer Science I  3       4
// Psychology 101      4       3

// Final GPA:          3.35

string studentName = "Sophia Johnson";
string course1Name = "English 101";
string course2Name = "Algebra 101";
string course3Name = "Biology 101";
string course4Name = "Computer Science I";
string course5Name = "Psychology 101";

int course1Credit = 3;
int course2Credit = 3;
int course3Credit = 4;
int course4Credit = 4;
int course5Credit = 3;


// Exercise - Store the numeric grade values for each course

// Course			    Grade		
// English 101		     A
// Algebra 101		     B
// Biology 101		     B
// Computer Science I	 B
// Psychology 101	     A


int gradeA = 4;
int gradeB = 3;

int course1Grade = gradeA;
int course2Grade = gradeB;
int course3Grade = gradeB;
int course4Grade = gradeB;
int course5Grade = gradeA;


// reformating below 
// Console.WriteLine($"{course1Name} {course1Grade} {course1Credit}");
// Console.WriteLine($"{course2Name} {course2Grade} {course2Credit}");
// Console.WriteLine($"{course3Name} {course3Grade} {course3Credit}");
// Console.WriteLine($"{course4Name} {course4Grade} {course4Credit}");
// Console.WriteLine($"{course5Name} {course5Grade} {course5Credit}");




// Calculate the sums of credit hours and grade points

// This initialization allows you to increment the sum while keeping your code organized.
int totalCreditHours = 0;

totalCreditHours += course1Credit;
totalCreditHours += course2Credit;
totalCreditHours += course3Credit;
totalCreditHours += course4Credit;
totalCreditHours += course5Credit;


int totalGradePoints = 0;

totalGradePoints += course1Credit * course1Grade;
totalGradePoints += course2Credit * course2Grade;
totalGradePoints += course3Credit * course3Grade;
totalGradePoints += course4Credit * course4Grade;
totalGradePoints += course5Credit * course5Grade;

// Console.WriteLine($"{totalGradePoints} {totalCreditHours}");



// Format the decimal output


// casting needing since working with integers 
decimal gradePointAverage = (decimal) totalGradePoints/totalCreditHours;


int leadingDigit = (int) gradePointAverage;

int firstDigit = (int) (gradePointAverage * 10) % 10;

int secondDigit = (int) (gradePointAverage * 100 ) % 10;

// Console.WriteLine($"Final GPA: {leadingDigit}.{firstDigit}{secondDigit}");

// Console.WriteLine($"Final GPA: {gradePointAverage}");




//Format the output using escaped character sequences

Console.WriteLine($"Student: {studentName}\n");

Console.WriteLine("Course\t\t\tGrade\tCredit Hours");

Console.WriteLine($"{course1Name}\t\t{course1Grade}\t\t{course1Credit}");
Console.WriteLine($"{course2Name}\t\t{course2Grade}\t\t{course2Credit}");
Console.WriteLine($"{course3Name}\t\t{course3Grade}\t\t{course3Credit}");
Console.WriteLine($"{course4Name}\t{course4Grade}\t\t{course4Credit}");
Console.WriteLine($"{course5Name}\t\t{course5Grade}\t\t{course5Credit}");

Console.WriteLine($"\nFinal GPA:\t\t{leadingDigit}.{firstDigit}{secondDigit}");