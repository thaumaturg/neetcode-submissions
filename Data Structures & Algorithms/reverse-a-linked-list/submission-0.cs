/**
 * Definition for singly-linked list.
 * public class ListNode {
 *     public int val;
 *     public ListNode next;
 *     public ListNode(int val=0, ListNode next=null) {
 *         this.val = val;
 *         this.next = next;
 *     }
 * }
 */
 
public class Solution
{
    public ListNode ReverseList(ListNode head)
    {
        // ListNode? currentNode = head;
        ListNode previousNode = null;
        ListNode nextNode = null;

        if (head is null)
        {
            return null;
        }

        while (head != null)
        {
            nextNode = head.next;
            head.next = previousNode;
            previousNode = head;
            head = nextNode;
        } 

        return previousNode;
    }
}


