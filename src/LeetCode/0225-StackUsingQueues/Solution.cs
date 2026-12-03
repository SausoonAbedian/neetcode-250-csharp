// 225. Implement Stack Using Queues (Easy)
// https://leetcode.com/problems/implement-stack-using-queues/
// Run the tests: .\check.ps1 225
namespace LC0225_StackUsingQueues;

// Use only standard queue operations (Queue<int>: Enqueue, Dequeue, Peek, Count).
public class MyStack
{
    private Queue<int> q1;
    private Queue<int> q2;
    private int top;

    public MyStack()
    {
        q1 = new Queue<int>();
        q2 = new Queue<int>();
        top = -1;
    }

    public void Push(int x)
    {
        q2.Enqueue(x);
        top = x;
    }

    public int Pop()
    {
        (q1, q2) = (q2, q1);

        while (q1.Count > 1)
        {
            if (q1.Count == 2)
                top = q1.Peek();

            q2.Enqueue(q1.Dequeue());
        }

        return q1.Dequeue();
    }

    public int Top()
    {
        return top;
    }

    public bool Empty()
    {
        return q1.Count + q2.Count == 0;
    }
}
