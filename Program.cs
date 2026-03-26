// MAIN MENU


Dictionary<string, int> StudentData = new Dictionary<String  ,int>(); // Declaring the dictionary
{

 bool first = true;
  
 while (first)
 {
  Console.WriteLine(
   "MAIN MENU\n(1) Manage Student Scores\n (2) View Records\n (3) Class Report\n (4) Exit Applicatio");

  string option = Console.ReadLine();

  if (int.TryParse(option, out _))
  {
   int known = int.Parse(option);


   switch (known)
   {

    case 1: //Manage Student Scores
     bool Second = true;

     while (Second)
     {
      Console.WriteLine(
       "MANAGE STUDENT SCORES\n 1. Add New Student Score\n2. Update Student Score\n3. Remove Student (Admin Option)\n4. Return to Main Menu\nPress any key to return to menu...");

      string choice = Console.ReadLine();

      if (int.TryParse(choice, out _))
      {
       int number = int.Parse(choice);

       switch (number)
       {


        case 1: // Add New Student Score

         Console.WriteLine("Input Student Name");
         var NewName = Console.ReadLine();

         Console.WriteLine("Input New Student Score");
         var NewScore = int.Parse(Console.ReadLine());

         StudentData.Add(NewName, NewScore);

         if ((NewScore > 0) && (NewScore < 100))

         {

          Console.WriteLine("new record added");
         }
         else
         {
          Console.WriteLine("invalid score");
         }
         Second = false;
         
         break;


        case 2: // Update Student Score

         Console.WriteLine("Input Student Name");
         var UpdateName = Console.ReadLine();

         Console.WriteLine("Input Student Score");
         var updateScore = int.Parse(Console.ReadLine());

         if ((updateScore > 0) && (updateScore < 100) &&
             (StudentData.ContainsKey(UpdateName))) // condition to save score
         {

          StudentData[UpdateName] = updateScore;

          Console.WriteLine("Student score Updated");
         }
         else
         {
          Console.WriteLine("Student Not Found");
         }

         Second = false;
         
         break;


        case 3: // Remove Student (Admin Option)
         int Admincode = 1234;

         Console.WriteLine("Input Admin Passcode");
         int Inputcode = int.Parse(Console.ReadLine());

         if (Admincode == Inputcode)
         {
          Console.WriteLine("///////////\nAccess Granted......\nInput Student Name");
          var RemoveName = Console.ReadLine();

          bool RemovedData = StudentData.Remove(RemoveName);

          if (RemovedData) // condition to save score
          {

           Console.WriteLine("///////////\nStudent Removed Successfully");
          }
          else
          {
           Console.WriteLine("Student not found");
          }
         }
         else
         {
          Console.WriteLine("invalid Admin code");
         }
         Second = false;
         
         break;

        case 4:
         Second = false;
         break;
        default:
         Console.WriteLine("returning to the main manu......");
         Second = false;
         break;


       }

      }
      else
      {
       Console.WriteLine("invalid Key.....\nInput Numeric Values Only");
      }

     }


     break;

    case 2: //View Records


     Console.WriteLine(
      "//////////////\nView Records\n 1. View All Students \n2. Search Student Result \n3. Return to Main Menu\nInput any key to Return to previous menu.......");

     string idk = Console.ReadLine();

     if (int.TryParse(idk, out _))
     {
      int numb = int.Parse(idk);

      switch (numb)
      {
       case 1: //View All Students

        foreach (var VARIABLE in StudentData)
        {
         int score = VARIABLE.Value;
         string grade;

         if (score >= 70)
          grade = "A";
         else if (score >= 60)
          grade = "B";
         else if (score >= 50)
          grade = "C";
         else
          grade = "F";


         Console.WriteLine("///////////\nStudent Name:" + VARIABLE.Key + "\n" + "Score:" + VARIABLE.Value + "\n" +
                           "grade:" + grade);
        }


        break;

       case 2: //Search Student Result

        Console.Write("Enter student name to search: ");
        string searchName = Console.ReadLine();

        if (StudentData.ContainsKey(searchName))
        {
         int score = StudentData[searchName];
         string grade;

         if (score >= 70)
          grade = "A";
         else if (score >= 60)
          grade = "B";
         else if (score >= 50)
          grade = "C";
         else
          grade = "F";

         Console.WriteLine("///////////");
         Console.WriteLine("Student Name: " + searchName);
         Console.WriteLine("Score: " + score);
         Console.WriteLine("Grade: " + grade);
        }
        else
        {
         Console.WriteLine("Student not found!");
        }


        break;

       case 3: // Return to Main Menu


        break;

       default:
        Console.WriteLine("returning to the previous menu....");
        break;

      }

      

     }

     else
     {
      Console.WriteLine("invalid Key.....\nInput Numeric Values Only");
     }
     
     break;

     



    case 3: //Class Report

     int Sum = 0;
     int totalStudents = StudentData.Count; // Number of students
     int highest = int.MinValue; // Smallest integer value
     int lowest = int.MaxValue; // Largest integer value

     Console.WriteLine("///////////\nClass Record");
     if (totalStudents > 0)
     {
      foreach (var StudentDatum in StudentData)
      {

       int studentScore = StudentDatum.Value;

       Sum += studentScore; // ADD all the scores



       if (studentScore > highest) // To check highest score
        highest = studentScore;


       if (studentScore < lowest) // check lowest score
        lowest = studentScore;



      }

      double average = (double)Sum / totalStudents; // calculate average
      Console.WriteLine("Average Score: " + average);
      Console.WriteLine("Total Students: " + totalStudents);
      Console.WriteLine("Highest Score: " + highest);
      Console.WriteLine("Lowest Score: " + lowest);

     }

     else
     {
      
      Console.WriteLine("No record found....");
     }






     break;


    case 4: //Exit Applicatio

     return;

    default:
     Console.WriteLine("invalid option");
     break;



   }

  }
  else
  {

   Console.WriteLine("invalid Key\n Input Numeric Values Only");

  }



  
 }

}


