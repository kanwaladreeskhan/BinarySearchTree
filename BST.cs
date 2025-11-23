using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BinarySearchTree
{
    internal class BST
    {
        Node root;
        public BST()
        {
            root = null;
        }
 
        public void Add(int data)
        {
            Node newNode = new Node(data);
            if (root == null)
            {
                root = newNode;
            }
            else { root = Insert(root, newNode); }
        }
        private Node Insert(Node r, Node n)
        {
            if (r == null)
            {
                r = n;
                return r;
            }
            else if (n.data < r.data)
            {
                r.left = Insert(r.left, n);
            }
            else
            {
                r.right = Insert(r.right, n);
            }
            return r;
        }
        public void DisplayTree()
        {
            if(root == null)
            {
                Console.WriteLine("The tree is empty!");
                return;
            }
            Inorder(root);
            Console.WriteLine();
            Preorder(root);
            Console.WriteLine();
            Postorder(root);
            Console.WriteLine();
        }
        private void Inorder(Node r)
        {
            if (r != null)
            {
                Inorder(r.left);
                Console.Write(" "+ r.data);
                Inorder(r.right);
            }
        }
        private void Preorder(Node r)
        {
            if (r != null)
            {
                Console.Write(" " + r.data);
                Preorder(r.left);
                Preorder(r.right);
            }
        }
        private void Postorder(Node r)
        {
            if (r != null)
            {
                Postorder(r.left);
                Postorder(r.right);
                Console.Write(" " + r.data);
            }
        }
         public void Find(int key)
        {
            Node result = Find(key, root);   
            if (result != null && result.data == key)
            {
                Console.WriteLine("{0} is found!", key);
            }
            else
            {
                Console.WriteLine("Key is not found!");
            }
        }
        private Node Find(int value, Node current)
        {
            if (current == null)
                return null;

            if (value<current.data)
            {
                if (value == current.data)
                {
                    return current;
                }
                else
                {
                    return Find(value,current.left);
                }
            }
            else
            {
                if (value == current.data)
                {
                    return current;
                }
                else
                {
                    return Find(value, current.right);
                }
            }
        }
    }
}
