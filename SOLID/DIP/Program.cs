/*
using DIP.Bad;
var emailService = new EmailService();
var userService = new UserService(emailService);
*/

using DIP.Good;
var emailService = new EmailServiceGood();
var userService = new UserService(emailService);


// funciona