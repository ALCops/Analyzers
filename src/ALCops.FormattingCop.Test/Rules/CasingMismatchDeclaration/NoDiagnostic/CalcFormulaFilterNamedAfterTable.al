table 50100 Salesperson
{
    fields
    {
        field(1; Code; Code[20]) { }
    }
}

table 50101 Item
{
    fields
    {
        field(1; Code; Code[20]) { }
    }
}

table 50102 Entry
{
    fields
    {
        field(1; salesperson; Code[20]) { }
        field(2; Kind; Enum Kind) { }
        field(3; Amount; Decimal) { }
    }
}

table 50103 MyTable
{
    fields
    {
        field(1; salesperson; Code[20]) { }
        field(2; Total; Decimal)
        {
            FieldClass = FlowField;
            CalcFormula = sum(Entry.Amount where([|salesperson|] = field([|salesperson|]), Kind = const([|item|])));
        }
    }
}

enum 50100 Kind
{
    value(0; item) { }
}
