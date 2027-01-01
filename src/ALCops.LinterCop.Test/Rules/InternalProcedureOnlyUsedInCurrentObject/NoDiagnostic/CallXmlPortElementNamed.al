xmlport 50100 MyXmlPort
{
    schema
    {
        textelement(Root)
        {
            tableelement(MyElement; MyTable)
            {
                trigger OnAfterGetRecord()
                begin
                    MyElement.MyProcedure();
                end;
            }
        }
    }
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }

    internal procedure [|MyProcedure|]()
    begin
    end;
}
