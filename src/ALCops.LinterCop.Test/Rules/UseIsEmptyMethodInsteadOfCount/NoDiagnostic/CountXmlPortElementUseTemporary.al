xmlport 50100 MyXmlPort
{
    schema
    {
        textelement(Root)
        {
            tableelement(MyElement; MyTable)
            {
                UseTemporary = true;

                trigger OnAfterInsertRecord()
                begin
                    if [|MyElement.Count() = 0|] then;
                end;
            }
        }
    }
}

table 50100 MyTable
{
    fields
    {
        field(1; "Entry No."; Integer) { }
    }
}
