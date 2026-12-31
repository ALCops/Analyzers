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

    layout { }
}

pageextension 50100 MyPageExt extends MyPage
{
    procedure Compute() Result: Integer
    begin
        Rec.Result := 5;
        [|exit(1);|]
    end;
}
