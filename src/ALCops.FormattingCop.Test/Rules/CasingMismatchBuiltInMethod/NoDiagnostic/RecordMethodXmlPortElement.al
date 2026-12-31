table 50100 First
{
    fields
    {
        field(1; Name; Text[50]) { }
    }

    procedure SetValue(NewValue: Text[50])
    begin
    end;
}

table 50101 Second
{
    fields
    {
        field(1; name; Text[50]) { }
    }

    procedure setvalue(NewValue: Text[50])
    begin
    end;
}

xmlport 50100 MyXmlPort
{
    schema
    {
        textelement(Root)
        {
            tableelement(FirstElement; First)
            {
                trigger OnAfterGetRecord()
                var
                    SecondRecord: Record Second;
                begin
                    FirstElement.[|SetRange|](Name);
                    if FirstElement.[|FindSet|]() then
                        FirstElement.[|Modify|]();
                    FirstElement.[|Modify|];
                    if not FirstElement.[|FindFirst|]() then
                        exit;
                    if not FirstElement.[|FindLast|] then
                        exit;
                end;
            }
        }
    }
}
