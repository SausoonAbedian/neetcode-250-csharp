// NeetCode: Stacks
// Run the tests: .\check.ps1 Stacks
using DynamicArrays;

namespace Stacks;

// Implementing a stack is trivial using a dynamic array
// (which we implemented earlier).
public class Stack
{
    private readonly DynamicArray _stack;

    public Stack()
    {
        _stack = new DynamicArray(1);
    }

    public void Push(int n)
    {
        _stack.PushBack(n);
    }

    // Remove and return the top element, or -1 if the stack is empty.
    public int Pop()
    {
        return Size() == 0 ? -1 : _stack.PopBack();
    }

    public int Size()
    {
        return _stack.GetSize();
    }
}
