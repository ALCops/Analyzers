codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        i: Integer;
    begin
        Codeunit.Run(Codeunit::[|MyCodeunit|]);
        i := Database::[|"My Table"|];
        i := Page::[|MyPage|];
        i := Report::[|MyReport|];
        i := Query::[|MyQuery|];
        i := Xmlport::[|MyXmlport|];
    end;
}

table 50100 "My Table"
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}

page 50100 MyPage { }

report 50100 MyReport { }

query 50100 MyQuery
{
    elements
    {
        dataitem(MyDataItem; "My Table")
        {
            column(MyColumn; MyField) { }
        }
    }
}

xmlport 50100 MyXmlport { schema { textelement(NodeName1) { } } }