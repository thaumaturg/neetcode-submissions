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
    public ListNode MergeTwoLists(ListNode list1, ListNode list2)
    {
        if (list1 is null)
        {
            return list2;
        }

        if (list2 is null)
        {
            return list1;
        }

        ListNode newHead = null;

        if (list1.val < list2.val)
        {
            newHead = list1;
            list1 = list1.next;
        }
        else
        {
            newHead = list2;
            list2 = list2.next;
        }

        ListNode lastNode = newHead;;

        while (true)
        {
            if (list1 == null)
            {
                lastNode.next = list2;
                break;
            }
            if (list2 == null)
            {
                lastNode.next = list1;
                break;
            }

            if (list1.val < list2.val)
            {
                lastNode.next = list1;
                list1 = list1.next;
            }
            else
            {
                lastNode.next = list2;
                list2 = list2.next;
            }

            lastNode = lastNode.next;
        }

        return newHead;
    }
}