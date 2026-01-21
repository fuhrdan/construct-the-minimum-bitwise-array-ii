//*****************************************************************************
//** 3315. Construct the Minimum Bitwise Array II                   leetcode **
//*****************************************************************************
//** Bits march with purpose, every zero and one aligned,                    **
//** Each shift a choice, no wandering path behind,                          **
//** From primes we carve the smallest truth we seek,                        **
//** For in every mask and move, there’s always a point to speak.            **
//*****************************************************************************

/**
 * Note: The returned array must be malloced, assume caller calls free().
 */
int* minBitwiseArray(int* nums, int numsSize, int* returnSize) {
    int* retnum = (int*)malloc(sizeof(int) * numsSize);
    for(int i = 0; i < numsSize; i++)
    {
        int n = nums[i];
        if((n & 1) == 0)
        { 
            retnum[i] = -1;
            continue;
        }
        
        int t = 0;
        int x = n;

        while((x & 1) != 0)
        {
            t++;
            x >>= 1;
        }
        if(t == 0)
            retnum[i] = -1;
        else
            retnum[i] = n - (1 << (t - 1));
    }
    *returnSize = numsSize;
    return retnum;
}