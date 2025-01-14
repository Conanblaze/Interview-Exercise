using System;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;

namespace Interview_Exercise
{
    public class BinTree
    {
        public BinTree(int value, BinTree? left, BinTree? right)
        {
            Value = value;
            Left = left;
            Right = right;
        }

        public int Value { get; set; }
        public BinTree? Left { get; set; }
        public BinTree? Right { get; set; }
    }

    public class Zipper
    {
        #region Private
        private readonly BinTree _node;
        private readonly Zipper? _parent;
        private readonly Func<BinTree, BinTree>? _modifyParent;

        private Zipper(BinTree tree, Zipper? parent = null, Func<BinTree, BinTree>? modifyParent = null)
        {
            _node = tree;
            _parent = parent;
            _modifyParent = modifyParent;
        }
        private BinTree ReplaceRight(BinTree newRight)
        {
            return new BinTree(_node.Value, _node.Left, newRight);
        }
        private BinTree ReplaceLeft(BinTree newLeft)
        {
            return new BinTree(_node.Value, newLeft, _node.Right);
        }
        #endregion

        public int Value()
        {
            return _node.Value;
        }

        public Zipper SetValue(int newValue)
        {
            var modified_node = new BinTree(newValue, _node.Left, _node.Right);
            return new Zipper(modified_node, _parent, _modifyParent);
        }

        public Zipper SetLeft(BinTree? binTree)
        {
            var modified_node = new BinTree(_node.Value, binTree, _node.Right);
            return new Zipper(modified_node, _parent, _modifyParent);
        }

        public Zipper SetRight(BinTree? binTree)
        {
            var modified_node = new BinTree(_node.Value, _node.Left, binTree);
            return new Zipper(modified_node, _parent, _modifyParent);
        }

        public Zipper? Left()
        {
            if (_node.Left == null)
                return null;
            else
            {
                return new Zipper(_node.Left, this, ReplaceLeft);
            }
        }

        public Zipper? Right()
        {
            if (_node.Right == null)
                return null;
            else
            {
                return new Zipper(_node.Right, this, ReplaceRight);
            }
        }
        public Zipper? Up()
        {
            if (_parent == null)
                return null;
            else
            {
                return new Zipper(_modifyParent!(_node), _parent._parent, _parent._modifyParent);
            }
        }

        public BinTree ToTree()
        {
            Zipper current = this;
            while (current._parent != null)
            {
                current = current.Up()!;
            }
            return current._node;
        }

        public static Zipper FromTree(BinTree node)
        {
            return new Zipper(node);
        }
    }
}
