// 155. Min Stack (Medium)
// https://leetcode.com/problems/min-stack/
// Run the tests: .\check.ps1 155
namespace LC0155_MinStack;

// Every operation must be O(1).
public class MinStack
{
    private Stack<int> _stack;
    private Stack<int> _min_stack;


    public MinStack()
    {
        _stack = new Stack<int>();
        _min_stack = new Stack<int>();
    }

    public void Push(int val)
    {
        _stack.Push(val);

        if (_min_stack.Count == 0 || _min_stack.Peek() > val)
            _min_stack.Push(val);
        else
            _min_stack.Push(_min_stack.Peek());
    }

    public void Pop()
    {
        if (_stack.Count == 0) return;

        _stack.Pop();
        _min_stack.Pop();
    }

    public int Top()
    {
        // Methods pop, top and getMin operations will always be called on non-empty stacks.

        return _stack.Peek();
    }

    public int GetMin()
    {
        // Methods pop, top and getMin operations will always be called on non-empty stacks.

        return _min_stack.Peek();
    }
}
