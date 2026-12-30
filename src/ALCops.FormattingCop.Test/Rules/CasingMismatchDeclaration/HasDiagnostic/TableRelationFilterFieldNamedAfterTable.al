table 50100 Salesperson
{
    fields
    {
        field(1; Code; Code[20]) { }
    }
}

table 50101 Foo
{
    fields
    {
        field(1; Code; Code[20]) { }
    }
}

table 50102 MyTable
{
    fields
    {
        field(1; salesperson; Code[20]) { }
        field(2; MyField; Code[20])
        {
            TableRelation = Foo where(Code = field([|Salesperson|]));
        }
    }

    keys
    {
        key(K; salesperson) { }
    }
}
