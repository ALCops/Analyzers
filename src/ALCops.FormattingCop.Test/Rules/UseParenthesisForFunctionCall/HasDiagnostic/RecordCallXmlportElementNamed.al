xmlport 50100 MyXmlport
{
    schema
    {
        textelement(Root)
        {
            tableelement(MyElement; MyTable)
            {
                trigger OnAfterGetRecord()
                begin
                    [|MyElement.FindFirst|];
                    if [|MyElement.IsEmpty|] then
                        exit;
                    [|MyElement.Modify|];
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
}
