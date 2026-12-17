# VTSPlugin Tooling
This is internal tooling.

Mainly used to write semi-automate writing of the boilerplate.

The reason why source generators weren't used, is because we weren't simply expanding existing classes and such, but creating new ones from VTube Studio's API.

Although, another reason is just that traversing the entire project with analyzers and generators is a pain, and it was faster to write a manual writer.

# Packet Generator
The idea is to generate all the packet elements using pre-defined rule sets.

