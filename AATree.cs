public class AATree
{
    // Класс узла дерева
    public class Node
    {
        public int Value;
        public int Level;
        public Node Left;
        public Node Right;

        public Node(int value)
        {
            Value = value;
            Level = 1;
            Left = NullNode;
            Right = NullNode;
        }
    }

    // Инициализация фиктивного (страж) узла для упрощения проверок на null
    public static readonly Node NullNode = new Node(0) { Level = 0 };
    public Node Root = NullNode;

    // Счётчик логических операций для бенчмарка
    public long OperationCount { get; set; }

    static AATree()
    {
        // Направляем ссылки фиктивного узла на самого себя
        NullNode.Left = NullNode;
        NullNode.Right = NullNode;
    }

    // Метод сброса счетчика перед каждым тестом
    public void ResetOperations()
    {
        OperationCount = 0;
    }

    // Операция Skew: устранение левого наклона (правое вращение)
    private Node Skew(Node node)
    {
        OperationCount++;
        if (node == NullNode) return node;

        if (node.Left.Level == node.Level)
        {
            Node left = node.Left;
            node.Left = left.Right;
            left.Right = node;
            return left;
        }
        return node;
    }

    // Операция Split: устранение спаренных правых ссылок (левое вращение)
    private Node Split(Node node)
    {
        OperationCount++;
        if (node == NullNode) return node;

        if (node.Right.Right.Level == node.Level)
        {
            Node right = node.Right;
            node.Right = right.Left;
            right.Left = node;
            right.Level++; // Увеличиваем уровень нового корня поддерева
            return right;
        }
        return node;
    }

    // Публичный метод вставки
    public void Insert(int value)
    {
        Root = Insert(Root, value);
    }

    // Рекурсивная вставка с последующей балансировкой
    private Node Insert(Node node, int value)
    {
        OperationCount++;
        if (node == NullNode) return new Node(value);

        if (value < node.Value)
            node.Left = Insert(node.Left, value);
        else if (value > node.Value)
            node.Right = Insert(node.Right, value);
        else
            return node; // Дубликаты игнорируем (уже есть в дереве)

        // Выполняем балансировку при обратном ходе рекурсии
        node = Skew(node);
        node = Split(node);
        return node;
    }

    // Публичный метод поиска элемента
    public bool Search(int value)
    {
        Node current = Root;
        while (current != NullNode)
        {
            OperationCount++;
            if (value == current.Value) return true;
            current = value < current.Value ? current.Left : current.Right;
        }
        return false;
    }

    // Публичный метод удаления
    public void Delete(int value)
    {
        Root = Delete(Root, value);
    }

    // Рекурсивное удаление узла
    private Node Delete(Node node, int value)
    {
        OperationCount++;
        if (node == NullNode) return node;

        if (value < node.Value)
            node.Left = Delete(node.Left, value);
        else if (value > node.Value)
            node.Right = Delete(node.Right, value);
        else
        {
            // Узел найден. Случай 1: один или ноль потомков
            if (node.Left == NullNode || node.Right == NullNode)
            {
                return node.Left != NullNode ? node.Left : node.Right;
            }
            // Случай 2: два потомка. Ищем преемника в правом поддереве
            else
            {
                Node successor = GetSuccessor(node.Right);
                node.Value = successor.Value;
                node.Right = Delete(node.Right, successor.Value);
            }
        }

        // Восстановление свойств AA-дерева после удаления
        node = UpdateLevel(node);
        node = Skew(node);
        node.Right = Skew(node.Right);
        if (node.Right != NullNode)
        {
            node.Right.Right = Skew(node.Right.Right);
        }

        node = Split(node);
        node.Right = Split(node.Right);
        return node;
    }

    // Поиск самого левого узла в поддереве (преемника)
    private Node GetSuccessor(Node node)
    {
        while (node.Left != NullNode)
        {
            OperationCount++;
            node = node.Left;
        }
        return node;
    }

    // Корректировка уровней узлов при удалении
    private Node UpdateLevel(Node node)
    {
        int idealLevel = Math.Min(node.Left.Level, node.Right.Level) + 1;
        if (idealLevel < node.Level)
        {
            node.Level = idealLevel;
            if (node.Right.Level > idealLevel)
            {
                node.Right.Level = idealLevel;
            }
        }
        return node;
    }
}