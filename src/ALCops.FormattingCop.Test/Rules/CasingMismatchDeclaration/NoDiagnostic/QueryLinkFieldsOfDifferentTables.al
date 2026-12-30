table 50100 First
{
    fields
    {
        field(1; Code; Code[20]) { }
    }
}

table 50101 Second
{
    fields
    {
        field(1; code; Code[20]) { }
    }
}

table 50102 MyTable
{
    fields
    {
        field(1; MyKey; Code[20]) { }
    }
}

query 50100 MyQuery
{
    elements
    {
        dataitem(Header; MyTable)
        {
            column(MyKey; MyKey) { }
            dataitem(A; First)
            {
                DataItemLink = [|Code|] = Header.MyKey;
                dataitem(B; Second)
                {
                    DataItemLink = Code = Header.MyKey;
                }
            }
        }
    }
}
