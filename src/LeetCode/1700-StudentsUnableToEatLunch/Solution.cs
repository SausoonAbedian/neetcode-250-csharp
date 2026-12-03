// 1700. Number of Students Unable to Eat Lunch (Easy)
// https://leetcode.com/problems/number-of-students-unable-to-eat-lunch/
// Run the tests: .\check.ps1 1700
namespace LC1700_StudentsUnableToEatLunch;

public class Solution
{
    // students[j] is the j-th student in the queue (0 = circular, 1 = square).
    // sandwiches[i] is the i-th sandwich in the stack (i = 0 is the top).
    // The front student takes the top sandwich if they prefer it, otherwise
    // they go to the end of the queue. Return how many students cannot eat.
    public int CountStudents(int[] students, int[] sandwiches)
    {
        var studentTypes = new int[2];

        studentTypes[0] = students.Count(a => a == 0);
        studentTypes[1] = students.Length - studentTypes[0];

        for (var i = 0; i < sandwiches.Length; i++)
        {
            if (studentTypes[sandwiches[i]] == 0)
                return sandwiches.Length - i;
            
            studentTypes[sandwiches[i]]--;
        }

        return 0;
    }
}
