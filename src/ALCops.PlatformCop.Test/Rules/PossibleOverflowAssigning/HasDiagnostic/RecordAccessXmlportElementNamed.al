xmlport 50100 MyXmlport
{
    schema
    {
        textelement(Root)
        {
            tableelement(MyElement; MyTable)
            {
                trigger OnAfterInsertRecord()
                var
                    MyLabelLbl: Label 'My Label';
                begin
                    MyElement.Get([|'ABCDEFGHIJK'|]); // 11 characters, exceeds Code[10]
                    MyElement.Validate(MyField, [|MyElement.MyLongField|]);
                    MyElement.SetFilter(MyField, '<>%1', [|MyElement.MyLongField|]);
                    MyElement.MyField := [|MyLabelLbl|];
                end;
            }
        }
    }
}

table 50100 MyTable
{
    fields
    {
        field(1; "No."; Code[10]) { }
        field(2; MyField; Code[10]) { }
        field(3; MyLongField; Code[20]) { }
    }
}
