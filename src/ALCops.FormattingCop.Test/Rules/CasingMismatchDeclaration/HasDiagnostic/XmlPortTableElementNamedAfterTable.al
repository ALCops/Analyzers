table 50100 ScanFailure
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}

xmlport 50100 MyXmlPort
{
    schema
    {
        textelement(Root)
        {
            tableelement(scanfailure; [|scanfailure|])
            {
                textelement(Child) { }
            }
        }
    }
}
