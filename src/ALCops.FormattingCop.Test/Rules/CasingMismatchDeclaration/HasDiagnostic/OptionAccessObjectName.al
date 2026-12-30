codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        i: Integer;
    begin
        Codeunit.Run(Codeunit::[|mycodeunit|]);
        i := Database::[|"MY TABLE"|];
        i := Page::[|mypage|];
        i := Report::[|myreport|];
        i := Query::[|myquery|];
        i := Xmlport::[|myxmlport|];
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