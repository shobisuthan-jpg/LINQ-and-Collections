class Student
{
	public string Name { get; set; }
	public string Department { get; set; }
	public int Marks { get; set; }

	public Student(string name, string department, int marks)
	{
		Name = name;
		Department = department;
		Marks = marks;
	}
}
