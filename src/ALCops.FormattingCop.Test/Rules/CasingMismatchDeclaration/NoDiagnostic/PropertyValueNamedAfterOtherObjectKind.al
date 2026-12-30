page 50000 MyPage
{
    PageType = List;
    SourceTable = [|MyObject|];
    CardPageId = MyObject;
}

table 50000 MyObject
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}

page 50001 myobject
{
}
