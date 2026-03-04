//*****************************************************************************
//** 86. Partition List                                             leetcode **
//*****************************************************************************
//** Two silent chains from one we weave,
//** Small to the left, the great we leave.
//** We stitch their ends, no nodes displaced
//** One pass we go, all cleanly spaced.
//*****************************************************************************

/**
 * Definition for singly-linked list.
 * struct ListNode {
 *     int val;
 *     struct ListNode *next;
 * };
 */
struct ListNode* partition(struct ListNode* head, int x) 
{
    if (head == NULL)
    {
        return NULL;
    }

    struct ListNode ltHead;
    struct ListNode gtHead;

    ltHead.val = -1;
    ltHead.next = NULL;

    gtHead.val = -1;
    gtHead.next = NULL;

    struct ListNode* lt = &ltHead;
    struct ListNode* gt = &gtHead;
    struct ListNode* curr = head;

    while (curr != NULL)
    {
        if (curr->val < x)
        {
            lt->next = curr;
            lt = lt->next;
        }
        else
        {
            gt->next = curr;
            gt = gt->next;
        }

        curr = curr->next;
    }

    gt->next = NULL;

    lt->next = gtHead.next;

    return ltHead.next;
}