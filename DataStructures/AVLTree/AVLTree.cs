using DataStructures.Models;

namespace DataStructures.AVLTree;

public class AVLTree
{
   private TreeNode? _root = null;

   public void Insert(int value)
   {
      if (_root == null)
      {
         _root = new TreeNode() { Value = value , HeightDiff = 0};
      }
      else
      {
         var currentNode = _root;
         while (currentNode != null)
         {
            if (currentNode.Value > value)
            {
               if (currentNode.Left != null) currentNode = currentNode.Left;
               else
               {
                  currentNode.Left = new TreeNode() { Value = value };
                  break;
               } 
            } else if (currentNode.Value < value)
            {
               if (currentNode.Right != null) currentNode = currentNode.Right;
               else
               {
                  currentNode.Right = new TreeNode() { Value = value };
                  break;
               }
            }
         }
      }
          
   }

   public TreeNode? GetRoot()
   {
      return _root;
   }
   
}