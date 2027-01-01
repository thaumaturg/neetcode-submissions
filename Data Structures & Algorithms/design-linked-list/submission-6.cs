public class MyLinkedList
{
    private class ListNode
    {
        public ListNode next;
        public int value;

        public ListNode(int val)
        {
            value = val;
            next = null;
        }
    }

    private ListNode head;
    private ListNode tail;
    private int length;

    public MyLinkedList()
    {
        head = null;
        tail = null;
        length = 0;
    }
    
    public int Get(int index)
    {
        if (index < 0)
        {
            return -1;
        }

        if (index >= length)
        {
            return -1;
        }

        ListNode currentNode = head;

        int value = 0;

        for (int i = 0; i <= index; i++)
        {
            if (i == index)
            {
                value = currentNode.value;
            }

            currentNode = currentNode.next;
        }

        return value;
    }
    
    public void AddAtHead(int val)
    {
        ListNode newListNode = new ListNode(val);

        if (head == null)
        {
            head = newListNode;
            tail = newListNode;
        }
        else
        {
            newListNode.next = head;
            head = newListNode;
        }

        length++;
    }
    
    public void AddAtTail(int val)
    {
        ListNode newListNode = new ListNode(val);

        if (tail == null)
        {
            head = newListNode;
            tail = newListNode;
        }
        else
        {
            tail.next = newListNode;
            tail = newListNode;
        }

        length++;
    }
    
    public void AddAtIndex(int index, int val)
    {
        if (index < 0)
        {
            return;
        }

        if (index > length)
        {
            return;
        }

        if (index == 0)
        {
            AddAtHead(val);
            return;
        }

        if (index == length)
        {
            AddAtTail(val);
            return;
        }

        ListNode currentNode = head;
        ListNode previousNode = null;
        ListNode newListNode = new ListNode(val);

        for (int i = 0; i <= index; i++)
        {
            if (i == index - 1)
            {
                previousNode = currentNode;
            }

            if (i == index)
            {
                previousNode.next = newListNode;
                newListNode.next = currentNode;
            }

            currentNode = currentNode.next;
        }

        length++;
    }
    
    public void DeleteAtIndex(int index)
    {
        if (index < 0)
        {
            return;
        }

        if (index >= length)
        {
            return;
        }

        if (length == 1)
        {
            head.next = null;
            head = null;
            tail = null;
            length--;
            return;
        }

        ListNode currentNode = head;
        ListNode previousNode = null;

        for (int i = 0; i <= index; i++)
        {
            if (i == index - 1)
            {
                previousNode = currentNode;
            }

            if (i == index)
            {
                if (index == 0)
                {
                    ListNode oldHead = head;
                    head = head.next;
                    oldHead.next = null;
                }
                else
                {
                    previousNode.next = currentNode.next;
                }
                
                if (currentNode.next == null)
                {
                    tail = previousNode;
                }

                currentNode.next = null;
            }

            currentNode = currentNode.next;
        }

        length--;
    }
}

/**
 * Your MyLinkedList object will be instantiated and called as such:
 * MyLinkedList obj = new MyLinkedList();
 * int param_1 = obj.Get(index);
 * obj.AddAtHead(val);
 * obj.AddAtTail(val);
 * obj.AddAtIndex(index,val);
 * obj.DeleteAtIndex(index);
 */