table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
        field(2; Result; Integer) { }
    }
}

page 50100 MyPage
{
    PageType = Card;
    SourceTable = MyTable;

    trigger OnQueryClosePage(CloseAction: Action) Result: Boolean
    begin
        Result := true;
        [|exit(false);|]
    end;
}
