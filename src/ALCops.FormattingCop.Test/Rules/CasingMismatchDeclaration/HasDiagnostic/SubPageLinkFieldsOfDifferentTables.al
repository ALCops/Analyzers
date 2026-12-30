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

page 50101 FirstPart
{
    PageType = ListPart;
    SourceTable = First;
}

page 50102 SecondPart
{
    PageType = ListPart;
    SourceTable = Second;
}

page 50100 MyPage
{
    SourceTable = MyTable;

    layout
    {
        area(Content)
        {
            part(A; SecondPart)
            {
                SubPageLink = [|Code|] = field(MyKey);
            }
            part(B; FirstPart)
            {
                SubPageLink = Code = field(MyKey);
            }
        }
    }
}
